using UnityEngine;

public class PlayerController : MonoBehaviour, IDescribable
{
    [SerializeField] private string playerName = "Kup";
    [SerializeField] private int maxHealth = 100;
    [SerializeField] private float speed = 5f;
    [SerializeField] private int maxShield = 50;

    private PlayerStats stats;
    private int health;
    private int shield;

    public int Health
    {
        get { return health; }
        set
        {
            if (value < 0)
            {
                health = 0;
            }
            else if (value > stats.MaxHealth)
            {
                health = stats.MaxHealth;
            }
            else
            {
                health = value;
            }
        }
    }

    public int Shield
    {
        get { return shield; }
        set
        {
            if (value < 0)
            {
                shield = 0;
            }
            else if (value > maxShield)
            {
                shield = maxShield;
            }
            else
            {
                shield = value;
            }
        }
    }

    public bool IsAlive
    {
        get { return health > 0; }
    }

    void Start()
    {
        stats = new PlayerStats(playerName, maxHealth, speed);
        Health = stats.MaxHealth;
        Debug.Log(stats.Name + " oyuna basladi. Can: " + Health);
    }

    void Update()
    {
        if (!IsAlive)
        {
            return;
        }

        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");

        Vector3 move = new Vector3(x, 0, z);
        transform.Translate(move * stats.Speed * Time.deltaTime);
    }

    public void TakeDamage(int amount)
    {
        int rest = amount - Shield;
        Shield = Shield - amount;

        if (rest > 0)
        {
            Health = Health - rest;
        }

        Debug.Log("Hasar aldin! Kalkan: " + Shield + " Can: " + Health);

        if (!IsAlive)
        {
            Debug.Log("OYUN BITTI");
        }
    }

    public void Heal(int amount)
    {
        Health = Health + amount;
        Debug.Log("Iyilestin! Can: " + Health);
    }

    public void AddShield(int amount)
    {
        Shield = Shield + amount;
        Debug.Log("Kalkan aldin! Kalkan: " + Shield);
    }

    public string Describe()
    {
        return playerName + ": en fazla " + maxHealth + " can, " + maxShield + " kalkan";
    }
}
