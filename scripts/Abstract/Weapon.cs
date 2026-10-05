public abstract class Weapon {
    // Base attributes for all weapons: attack speed, damage, and range.
    // These are the fundamental characteristics that every weapon will have.
    public string name { get; set; }
    public string description { get; set; }
    public int attackSpeed { get; set; }
    public int damage { get; set; }
    public int range { get; set; }

    public Weapon(string name, string description, int attackSpeed, int damage, int range){
        // Initialize the weapon.
        // We're setting the base values for attack speed, damage, and range.
        this.name = name;
        this.description = description;
        this.attackSpeed = attackSpeed;
        this.damage = damage;
        this.range = range;
    }

    // Making abstract ensures that all specific weapon types must implement their own attack behavior.
    public abstract void attack();
    // Attack pattern will be implemented by the weapons themselves.

    // Simple getters and setters for the base attributes.
    public string getName() {
        return this.name;
    }
    public string getDescription() {
        return this.description;
    }
    public int getAttackSpeed() {
        return this.attackSpeed;
    }
    public int getDamage() {
        return this.damage;
    }
    public int getRange() {
        return this.range;
    }
    public void setName(string newName) {
        this.name = newName;
    }
    public void setDescription(string newDescription) {
        this.description = newDescription;
    }
    public void setAttackSpeed(int newAttackSpeed) {
        this.attackSpeed = newAttackSpeed;
    }
    public void setDamage(int newDamage) {
        this.damage = newDamage;
    }
    public void setRange(int newRange) {
        this.range = newRange;
    }
}
