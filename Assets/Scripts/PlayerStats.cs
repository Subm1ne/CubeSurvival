// DATA CLASS: oyuncunun kimlik kartı.
// Normal bir C# sınıfı: ": MonoBehaviour" YOK, sahnedeki bir objeye takılmaz.
// Sadece oyuncunun bilgilerini tutar: isim, maksimum can, hız.
public class PlayerStats
{
    private string name;                 // Oyuncunun ismi (gizli)
    private int maxHealth;               // Maksimum can (gizli)
    private float speed;                 // Hareket hızı (gizli)

    // CONSTRUCTOR: "new PlayerStats(...)" yazınca bu çalışır.
    // Adı sınıfın adıyla aynı, dönüş tipi yok.
    public PlayerStats(string name, int maxHealth, float speed)
    {
        this.name = name;                // Gelen ismi kendi alanıma kaydet (this.name = sınıfın alanı)
        this.maxHealth = maxHealth;      // Gelen maksimum canı kaydet
        this.speed = speed;              // Gelen hızı kaydet
    }

    public string Name                   // Property: ismi dışarıya verir
    {
        get { return name; }             // Sadece get var, yani okunur ama değiştirilemez
    }

    public int MaxHealth                 // Property: maksimum canı dışarıya verir
    {
        get { return maxHealth; }        // Sadece okunur
    }

    public float Speed                   // Property: hızı dışarıya verir
    {
        get { return speed; }            // Sadece okunur
    }
}
