using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private string playerName = "Kup";
    [SerializeField] private int maxHealth = 100;
    [SerializeField] private float speed = 5f;

    private PlayerStats stats;
    private int health;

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
        Health = Health - amount;
        Debug.Log("Hasar aldin! Can: " + Health);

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
}
