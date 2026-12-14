using MonsterCaptureSim.Services;
using MonsterCaptureSim.Models;
using MonsterCaptureSim.Interfaces;

Random random = new Random();
IEncounterGenerator encounterGenerator = new RandomEncounterGenerator(random);

for (int i = 0; i < 20; i++)
{
    Monster monster = encounterGenerator.GenerateEncounter();
    Console.WriteLine(monster.GetInfo());
}