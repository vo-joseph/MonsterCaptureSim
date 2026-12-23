# MonsterCaptureSim

A small console game written in C# (.NET 10). Random monsters appear and you choose whether to try to capture one or run away. Rarer monsters are worth more points but are much harder to catch, and your final score goes on a saved leaderboard.

**Tech:** C# · .NET 10 · MSTest · System.Text.Json · async/await

```
This is a Slime! I heard 75% of people can catch it!
You currently have: 5 captures remaining and 3 runs remaining!
Your current score is: 0!
(C)apture, (R)un, or (Q)uit? C
You captured a Slime! Nice catch!

...

=== TOP SCORES ===
1. Joseph: 125
2. Player2: 50
```

## How to play

- Each encounter shows a monster. Choose **(C)apture**, **(R)un** or **(Q)uit**.
- Every capture attempt uses one of your 5 attempts, whether it succeeds or not.
- You can run away up to 3 times.
- Monsters come in four rarities with different catch chances: Common (75%), Uncommon (50%), Rare (25%) and Legendary (1%). Rarer monsters appear less often.
- The game ends when you use all 5 attempts or quit. Finish a game to enter your name and save your score.

## Running it

Requires the [.NET 10 SDK](https://dotnet.microsoft.com/download).

```
dotnet run --project MonsterCaptureSim
dotnet test
```

## Design highlights

- **Dependency injection:** `GameEngine` receives its encounter generator and capture roller through constructor-injected interfaces, so the game rules contain no randomness and can be tested deterministically.
- **Inheritance:** an abstract `Monster` base class with one subclass per rarity, each overriding its catch rate and point value.
- **Single responsibility:** state lives in `GameSession`, rules in `GameEngine`, and randomness, console I/O and persistence each sit in their own class.
- **Async JSON persistence:** the leaderboard is stored with `System.Text.Json` behind an `ILeaderboardStore` interface, using async file I/O.
- **Unit Tested:** 13 MSTest unit tests, each checking one behavior, using fake implementations of the interfaces instead of real randomness or real files.

## Project structure

```
MonsterCaptureSim/
├── MonsterCaptureSim/              # the game
│   ├── Program.cs                  # composition root and console game loop
│   ├── Models/
│   │   ├── Monster.cs              # abstract base class
│   │   ├── CommonMonster.cs        # one subclass per rarity
│   │   ├── UncommonMonster.cs
│   │   ├── RareMonster.cs
│   │   ├── LegendaryMonster.cs
│   │   ├── Rarity.cs               # rarity enum
│   │   ├── GameSession.cs          # state of one game
│   │   └── LeaderboardEntry.cs     # a saved name and score
│   ├── Interfaces/
│   │   ├── IEncounterGenerator.cs
│   │   ├── ICaptureRoller.cs
│   │   └── ILeaderboardStore.cs
│   ├── Services/
│   │   ├── GameEngine.cs           # game rules
│   │   ├── RandomEncounterGenerator.cs
│   │   └── RandomCaptureRoller.cs
│   └── Data/
│       └── JsonLeaderboardStore.cs # async JSON persistence
└── MonsterCaptureSim.Tests/        # MSTest project
    ├── GameEngineTests.cs
    ├── JsonLeaderboardStoreTests.cs
    ├── FakeEncounterGenerator.cs   # test doubles
    └── FakeCaptureRoller.cs
```
