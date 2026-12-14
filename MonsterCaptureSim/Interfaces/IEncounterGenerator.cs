using System;

using MonsterCaptureSim.Models;

namespace MonsterCaptureSim.Interfaces;

public interface IEncounterGenerator
{
    Monster GenerateEncounter();
}
