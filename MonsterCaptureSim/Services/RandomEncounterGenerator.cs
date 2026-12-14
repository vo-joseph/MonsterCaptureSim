using System;

using MonsterCaptureSim.Models;
using MonsterCaptureSim.Interfaces;

namespace MonsterCaptureSim.Services;

public class RandomEncounterGenerator(Random random) : IEncounterGenerator
{
    private readonly Dictionary<Rarity, string[]> monsterNamePools = new()
    {
        [Rarity.Common] = ["Slime", "Goblin", "Rat"],
        [Rarity.Uncommon] = ["Giant Rat", "Hobgoblin", "Dire Wolf"],
        [Rarity.Rare] = ["Griffon", "Chimera", "Hydra"], 
        [Rarity.Legendary] = ["Golden Dragon", "Fiery Phoenix", "Ancient Undead Lich"],
    };
    public Rarity GenerateRandomRarity()
    {
        int randomValue = random.Next(1, 101); // Generates a random number between 1 and 100

        if (randomValue <= 70)
        {
            return Rarity.Common;
        }
        else if (randomValue <= 90)
        {
            return Rarity.Uncommon;
        }
        else if (randomValue <= 99)
        {
            return Rarity.Rare;
        }
        else
        {
            return Rarity.Legendary;
        }
    }

    public Monster GenerateEncounter()
    {
        Rarity rarity = GenerateRandomRarity();
        string monsterName = GetMonsterName(rarity);

        return rarity switch
        {
            Rarity.Common => new CommonMonster(monsterName),
            Rarity.Uncommon => new UncommonMonster(monsterName),
            Rarity.Rare => new RareMonster(monsterName),
            Rarity.Legendary => new LegendaryMonster(monsterName),
            _ => throw new InvalidOperationException("Invalid rarity generated."),
        };
    }

    private string GetMonsterName(Rarity rarity)
    {
        string[] pool = monsterNamePools[rarity];
        int randomIndex = random.Next(pool.Length);
        return pool[randomIndex];
    }
}
