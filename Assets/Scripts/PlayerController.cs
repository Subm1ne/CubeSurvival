using UnityEngine;                                    // Unity'nin hazır kodlarını kullanmak için

// ANA KARAKTER: klavyeyle hareket eden mavi küp.
public class PlayerController : MonoBehaviour         // MonoBehaviour sayesinde objeye takılabiliyor
{
    [SerializeField] private string playerName = "Kup";  // Inspector'da görünen isim
    [SerializeField] private int maxHealth = 100;        // Inspector'da görünen maksimum can
    [SerializeField] private float speed = 5f;           // Inspector'da görünen hız (f = float)

    private PlayerStats stats;     // Data class'tan oluşturacağımız nesne
    private int health;            // ASIL can değeri (gizli)

    // KORUMALI DEĞER: can bu property'den geçmek zorunda.
    // Can asla 0'ın altına inmez, maksimumun üstüne çıkmaz.
    public int Health
    {
        get { return health; }     // Canı soran olursa söyle
        set                        // Canı değiştiren olursa kontrol et (value = yeni değer)
        {
            if (value < 0)                       // Yeni değer 0'dan küçükse
            {
                health = 0;                      // 0 yap (can eksi olmaz)
            }
            else if (value > stats.MaxHealth)    // Yeni değer maksimumdan büyükse
            {
                health = stats.MaxHealth;        // Maksimum yap (100'ü geçmez)
            }
            else                                 // Normal bir değerse
            {
                health = value;                  // Olduğu gibi kaydet
            }
        }
    }

    // HESAPLANAN PROPERTY: sadece get var, bir yere kaydedilmez.
    public bool IsAlive
    {
        get { return health > 0; }     // Can 0'dan büyükse true (yaşıyor), değilse false
    }

    void Start()                       // Oyun başlayınca 1 KERE çalışır
    {
        stats = new PlayerStats(playerName, maxHealth, speed);    // Data class'tan nesne oluştur (new)
        Health = stats.MaxHealth;                                 // Canı fulle başlat
        Debug.Log(stats.Name + " oyuna basladi. Can: " + Health); // Console'a yaz
    }

    void Update()                      // HER KAREDE çalışır (saniyede onlarca kez)
    {
        if (!IsAlive)                  // Ölü müyüz? (! = değil)
        {
            return;                    // Öyleyse aşağıyı çalıştırma, küp donsun
        }

        float x = Input.GetAxis("Horizontal");   // A/D tuşları: -1 sol, +1 sağ, 0 basılmıyor
        float z = Input.GetAxis("Vertical");     // W/S tuşları: -1 geri, +1 ileri

        Vector3 move = new Vector3(x, 0, z);     // Gidilecek yön (y = 0, zıplama yok)
        transform.Translate(move * stats.Speed * Time.deltaTime);  // Küpü o yöne kaydır
    }

    public void TakeDamage(int amount) // TUZAK bunu çağırır
    {
        Health = Health - amount;      // Canı azalt (setter 0'ın altına düşürmez)
        Debug.Log("Hasar aldin! Can: " + Health);

        if (!IsAlive)                  // Can bittiyse
        {
            Debug.Log("OYUN BITTI");
        }
    }

    public void Heal(int amount)       // İKSİR bunu çağırır
    {
        Health = Health + amount;      // Canı artır (setter maksimumu geçirmez)
        Debug.Log("Iyilestin! Can: " + Health);
    }
}
