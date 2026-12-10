using UnityEngine;

// ANA KARAKTER: klavyeyle hareket eden küp.
public class PlayerController : MonoBehaviour
{
    // Inspector'dan ayarlanan değerler (private ama Inspector'da görünür)
    [SerializeField] private string playerName = "Kup";
    [SerializeField] private int maxHealth = 100;
    [SerializeField] private float speed = 5f;

    private PlayerStats stats;   // data class'tan oluşturacağımız nesne
    private int health;          // asıl can değeri (gizli)

    // KORUMALI DEĞER: can asla 0'ın altına, maksimumun üstüne çıkamaz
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

    // HESAPLANAN PROPERTY: sadece get var, can 0'dan büyükse yaşıyor
    public bool IsAlive
    {
        get { return health > 0; }
    }

    // Oyun başlayınca 1 kere çalışır
    void Start()
    {
        stats = new PlayerStats(playerName, maxHealth, speed);
        Health = stats.MaxHealth;
        Debug.Log(stats.Name + " oyuna basladi. Can: " + Health);
    }

    // Her karede (frame) çalışır
    void Update()
    {
        if (!IsAlive)
        {
            return; // öldüysek hareket etme
        }

        float x = Input.GetAxis("Horizontal"); // A/D veya sol/sağ ok
        float z = Input.GetAxis("Vertical");   // W/S veya yukarı/aşağı ok

        Vector3 move = new Vector3(x, 0, z);
        transform.Translate(move * stats.Speed * Time.deltaTime);
    }

    // Tuzak bunu çağırır: canı azaltır
    public void TakeDamage(int amount)
    {
        Health = Health - amount;
        Debug.Log("Hasar aldin! Can: " + Health);

        if (!IsAlive)
        {
            Debug.Log("OYUN BITTI");
        }
    }

    // İksir bunu çağırır: canı artırır
    public void Heal(int amount)
    {
        Health = Health + amount;
        Debug.Log("Iyilestin! Can: " + Health);
    }
}
