namespace PawsofInferno.scripts;

using Godot;

public partial class EnvironmentGeneration
{
    [ExportGroup("Puzzle Progress Music")]
    [Export] private AudioStreamPlayer _music0;
    [Export] private AudioStreamPlayer _music1;
    [Export] private AudioStreamPlayer _music2;

    private AudioStreamPlayer[] _progressMusic;
    private int _musicPuzzleCount;
    private int _musicPuzzlesCompleted;
    private int _nextMusicStage;

    private void InitializePuzzleMusic()
    {
        _musicPuzzleCount = 0;
        _musicPuzzlesCompleted = 0;
        _nextMusicStage = 0;
        _progressMusic = new[] { _music0, _music1, _music2 };

        // All three references and audio streams must be assigned in the Inspector.
        foreach (AudioStreamPlayer music in _progressMusic)
        {
            if (!IsInstanceValid(music) || music.Stream == null)
            {
                GD.PushWarning("Assign Music+0, Music+1, and Music+2 under Puzzle Progress Music.");
                _progressMusic = null;
                return;
            }
        }

        if (_music0 == _music1 || _music0 == _music2 || _music1 == _music2)
        {
            GD.PushWarning("Puzzle Progress Music needs three different AudioStreamPlayer nodes.");
            _progressMusic = null;
            return;
        }

        foreach (AudioStreamPlayer music in _progressMusic)
        {
            // Disable Loop on the audio files so Finished can mark loop boundaries.
            music.Stop();
            music.Finished += OnMusicLoopFinished;
        }

        _music0.Play();
    }

    private void OnPuzzleCompletedMusic(Vector2 worldPosition)
    {
        _musicPuzzlesCompleted++;

        // Integer division gives the first count strictly above half the puzzles.
        int majority = _musicPuzzleCount / 2 + 1;
        _nextMusicStage = _musicPuzzlesCompleted >= majority
            ? 2
            : _musicPuzzlesCompleted >= 1 ? 1 : 0;

        // Keep the current track playing. The next boundary applies this stage.
    }

    private void OnMusicLoopFinished()
    {
        if (_progressMusic == null)
            return;

        // Repeat the current version or switch to the latest unlocked version.
        // Several completions in one loop can go straight from Music+0 to Music+2.
        _progressMusic[_nextMusicStage].Play();
    }
}
