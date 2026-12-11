public class PlayerStats
{
    private string name;
    private int maxHealth;
    private float speed;

    public PlayerStats(string name, int maxHealth, float speed)
    {
        this.name = name;
        this.maxHealth = maxHealth;
        this.speed = speed;
    }

    public string Name
    {
        get { return name; }
    }

    public int MaxHealth
    {
        get { return maxHealth; }
    }

    public float Speed
    {
        get { return speed; }
    }
}
