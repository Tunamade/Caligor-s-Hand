namespace IblisinEliClone.Models;

public class GameEntity
{
    public string Name { get; set; } = "";
    public int Health { get; set; }
    public int MaxHealth { get; set; }
    public int AttackCooldown { get; set; } = 1;
    public int BaseDamage { get; set; } = 10;
    
    // Görsel Özellikler
    public string ImageEmoji { get; set; } = "👾"; 
    public string ImageUrl { get; set; } = ""; 
    public string BackgroundImageUrl { get; set; } = "images/battle_bg.jpg"; 
    
    // YENİ: Ekonomi ve Güçlendirme Özellikleri
    public int Gold { get; set; } = 0;
    public int BonusDiscard { get; set; } = 0;        // Satın alınan ekstra ıskarta hakkı
    public bool HasDoubleDamage { get; set; } = false; // Satın alınan 2x hasar özelliği

    public List<Card> Hand { get; set; } = new();

    public void TakeDamage(int amount)
    {
        Health -= amount;
        if (Health < 0) Health = 0;
    }
}