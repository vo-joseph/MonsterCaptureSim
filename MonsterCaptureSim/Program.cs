using MonsterCaptureSim.Services;
using MonsterCaptureSim.Models;
using MonsterCaptureSim.Interfaces;
using MonsterCaptureSim.Data;

Random random = new Random();
IEncounterGenerator encounterGenerator = new RandomEncounterGenerator(random);
ICaptureRoller captureRoller = new RandomCaptureRoller(random);

GameEngine gameEngine = new GameEngine(encounterGenerator, captureRoller);

while (!gameEngine.CurrentSession.IsGameOver)
{
    Monster currentMonster = gameEngine.StartEncounter();

    bool currentSessionInProgress = true;
    while (currentSessionInProgress)
    {
        Console.WriteLine(currentMonster.GetInfo());
        Console.WriteLine($"You currently have: {gameEngine.CurrentSession.CapturesRemaining} captures remaining and {gameEngine.CurrentSession.RunsRemaining} runs remaining!");
        Console.WriteLine($"Your current score is: {gameEngine.CurrentSession.TotalPoints}!");

        Console.Write("(C)apture, (R)un, or (Q)uit? ");
        string? input = Console.ReadLine();

        switch (input?.ToUpper())
        {
            case "C":
                if (gameEngine.TryCaptureCurrentMonster())
                {
                    Console.WriteLine($"You captured a {currentMonster.Name}! Nice catch!");
                }
                else
                {
                    Console.WriteLine("The monster got away! You'll catch one next time!");
                }
                currentSessionInProgress = false;
                break;
            case "R":
                if (gameEngine.Run())
                {
                    Console.WriteLine("You ran away!");
                    currentSessionInProgress = false;
                }
                else
                {
                    Console.WriteLine("You don't have any runs left!");
                }
                break;
            case "Q":
                Console.WriteLine("Quitting game (Progress not saved)...");
                currentSessionInProgress = false;
                gameEngine.Quit();
                break;
            default:
                Console.WriteLine("Incorrect input! Please enter C, R, or Q!");
                break;
        }
    }
}

if (gameEngine.CurrentSession.PlayerQuit)
{
    Console.WriteLine("Thanks for trying the game!");
}
else
{
    Console.WriteLine("Congratulations! You finished the game!");
    Console.WriteLine($"Your final score is: {gameEngine.CurrentSession.TotalPoints}! Nice!");
    Console.Write("You captured these monsters: ");
    if (gameEngine.CurrentSession.CapturedMonsters.Count != 0)
    {
        Console.WriteLine(string.Join(", ", gameEngine.CurrentSession.CapturedMonsters.Select(monster => monster.Name)));
    }
    else
    {
        Console.WriteLine("No monsters captured. Better luck next time!");
    }

    Console.Write("Please enter your name: ");
    string? playerName = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(playerName))
    {
        playerName = "Player";
    }

    ILeaderboardStore leaderboardStore = new JsonLeaderboardStore("leaderboard.json");
    bool saveSuccess = await leaderboardStore.SaveLeaderboardEntryAsync(new LeaderboardEntry(playerName, gameEngine.CurrentSession.TotalPoints));
    if (saveSuccess)
    {
        Console.WriteLine("Score saved to leaderboard!");
    }
    else
    {
        Console.WriteLine("Error...Could not save score.");
    }

    List<LeaderboardEntry> leaderboardEntries = await leaderboardStore.LoadLeaderboardAsync();
    if (leaderboardEntries.Count == 0)
    {
        Console.WriteLine("=== NO LEADERBOARD CURRENTLY ===");
    }
    else
    {
        List<LeaderboardEntry> topEntries = leaderboardEntries.OrderByDescending(entry => entry.Score).Take(5).ToList();

        Console.WriteLine("=== TOP SCORES ===");
        for (int i = 0; i < topEntries.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {topEntries[i].PlayerName}: {topEntries[i].Score}");
        }
    }
}