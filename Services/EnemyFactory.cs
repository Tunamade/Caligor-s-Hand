using IblisinEliClone.Models;

namespace IblisinEliClone.Services;

public static class EnemyFactory
{
    public static GameEntity CreateEnemy(int difficulty)
    {
        return difficulty switch
        {
            1 => new GameEntity { 
                Name = "Owlbear", MaxHealth = 50, Health = 50, AttackCooldown = 1, BaseDamage = 5, 
                ImageEmoji = "", ImageUrl = "images/Owlbear.png",
                BackgroundImageUrl = "images/Owlbear arena.png" 
            },
            2 => new GameEntity { 
                Name = "Taş Golem", MaxHealth = 100, Health = 100, AttackCooldown = 3, BaseDamage = 25, 
                ImageEmoji = "", ImageUrl = "images/Golem.png",
                BackgroundImageUrl = "images/Golemarena.png" 
            },
            3 => new GameEntity { 
                Name = "Magmaros", MaxHealth = 120, Health = 120, AttackCooldown = 1, BaseDamage = 15, 
                ImageEmoji = "", ImageUrl = "images/Magmaros.png",
                BackgroundImageUrl = "images/Magmaros arena.png" 
            },
            4 => new GameEntity { 
                Name = "Centaur", MaxHealth = 150, Health = 150, AttackCooldown = 2, BaseDamage = 18, 
                ImageEmoji = "", ImageUrl = "images/Centaur.png",
                BackgroundImageUrl = "images/Centaur arena.png" 
            },
            5 => new GameEntity { 
                Name = "Lich", MaxHealth = 80, Health = 80, AttackCooldown = 2, BaseDamage = 35, 
                ImageEmoji = "", ImageUrl = "images/Lich.png",
                BackgroundImageUrl = "images/Lich arena.png" 
            },
            6 => new GameEntity { 
                Name = "Caligor", MaxHealth = 350, Health = 350, AttackCooldown = 2, BaseDamage = 45, 
                ImageEmoji = "", ImageUrl = "images/Caligor.png",
                BackgroundImageUrl = "images/Caligor arena.png" 
            },
            _ => new GameEntity { 
                Name = "Gölge", MaxHealth = 10, Health = 10, BaseDamage = 1, 
                ImageEmoji = "", ImageUrl = "images/shadow.jpg",
                BackgroundImageUrl = "images/default_bg.jpg" 
            }
        };
    }
}