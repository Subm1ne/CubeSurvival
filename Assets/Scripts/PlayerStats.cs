// DATA CLASS: normal bir C# sınıfı (MonoBehaviour DEĞİL).
// Sadece oyuncunun bilgilerini tutar: isim, maksimum can, hız.
public class PlayerStats
{
    // private alanlar: dışarıdan direkt değiştirilemez
    private string name;
    private int maxHealth;
    private float speed;

    // Constructor: "new PlayerStats(...)" yazınca burası çalışır
    public PlayerStats(string name, int maxHealth, float speed)
    {
        this.name = name;
        this.maxHealth = maxHealth;
        this.speed = speed;
    }

    // Property'ler: dışarıdan sadece OKUNABİLİR (sadece get var)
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
