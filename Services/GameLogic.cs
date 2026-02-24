using IblisinEliClone.Models;

namespace IblisinEliClone.Services;

public static class GameLogic
{
    public static (int Damage, string Message) CalculateDamage(List<Card> selected)
    {
        var sorted = selected.OrderBy(c => c.Value).ToList();
        var groups = selected.GroupBy(c => c.Rank).OrderByDescending(g => g.Count()).ToList();
        bool isSuit = selected.GroupBy(c => c.Suit).Count() == 1;
        bool isSeq = IsSequence(sorted);

        if (selected.Count == 5 && isSuit && isSeq && sorted.Last().Rank == "K" && sorted.First().Rank == "A") return (2000, "🔥 İBLİSİN ELİ!");
        if (selected.Count == 5 && isSuit && isSeq) return (600, "⚡ HÜCUM GÜRUHU!");
        if (groups.Any(g => g.Count() == 4)) return (400, "💥 DÖRTLÜ!");
        if (selected.Count == 5 && groups.Count == 2 && groups[0].Count() == 3) return (175, "🛡️ BÜYÜK BÖLÜK!");
        if (selected.Count == 5 && isSuit) return (125, "🌊 GÜRUH!");
        if (selected.Count == 5 && isSeq) return (100, "🏃 MARŞ!");
        if (groups.Any(g => g.Count() == 3)) return (80, "🗡️ ÜÇLÜ!");
        if (groups.Count(g => g.Count() == 2) == 2) return (40, "⚔️ İKİLİ SET!");
        if (groups.Any(g => g.Count() == 2)) return (20, "🥢 İKİLİ!");

        return (10, "🎯 Tekli Vuruş");
    }

    private static bool IsSequence(List<Card> s)
    {
        if (s.Count < 5) return false;
        for (int i = 0; i < s.Count - 1; i++)
            if (s[i + 1].Value != s[i].Value + 1) return false;
        return true;
    }
    
    public static List<Card> CreateDeck()
    {
        var deck = new List<Card>();
        string[] suits = { "Kupa", "Maça", "Karo", "Sinek" };
        string[] ranks = { "A", "2", "3", "4", "5", "6", "7", "8", "9", "10", "J", "Q", "K" };
        
        foreach (var s in suits)
            for (int i = 0; i < ranks.Length; i++)
                deck.Add(new Card { Suit = s, Rank = ranks[i], Value = i + 1 });
        
        return deck.OrderBy(x => Guid.NewGuid()).ToList();
    }
}