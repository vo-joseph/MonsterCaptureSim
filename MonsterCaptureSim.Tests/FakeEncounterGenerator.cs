using System;
using MonsterCaptureSim.Interfaces;
using MonsterCaptureSim.Models;

namespace MonsterCaptureSim.Tests;

public class FakeEncounterGenerator(Monster monster) : IEncounterGenerator
{
    public Monster GenerateEncounter()
    {
        return monster;
    }
}
