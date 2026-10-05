using Godot;

namespace PawsofInferno.scripts;

public abstract partial class CustomEntity : CharacterBody2D {

    // Base attributes for all entities: health, movement speed, and position.
    protected string _name;
    protected string _description;
    protected int _currentHealth;
    protected int _maxHealth;
    protected float _movementSpeed;
    protected bool _alive;




    // Writting this before opening godot
    // Assuming Vector2 is the type we are using.
    // Can be removed if this is not needed.

    public bool takeDamage(int damage) {
        // If the entity is invincible, it cannot take damage.
        // Returns if entity has died as a result of this damage.
        if (this._currentHealth == -1) {return false;}

        // remove health and check if health is below zero.
        this._currentHealth -= damage;
        if (this._currentHealth <= 0) {this._currentHealth = 0; return true;}
        return false;
    }

    public string getName() {
        return this._name;
    }
    public string getDescription() {
        return this._description;
    }
    public int getHealth() {
        return this._currentHealth;
    }
    public float getMovementSpeed() {
        return this._movementSpeed;
    }
    public void setHealth(int newHealth) {
        this._currentHealth = newHealth;
    }
    public void setName(string newName) {
        this._name = newName;
    }
    public void setDescription(string newDescription) {
        this._description = newDescription;
    }
    public void setMovementSpeed(float newMovementSpeed) {
        this._movementSpeed = newMovementSpeed;
    }
}