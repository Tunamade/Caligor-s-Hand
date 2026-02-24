namespace IblisinEliClone.Models;

public class Card
{
    public string Suit { get; set; } = string.Empty;
    public string Rank { get; set; } = string.Empty;
    public int Value { get; set; }
    public bool IsSelected { get; set; } = false;
}