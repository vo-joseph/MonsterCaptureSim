using System;

namespace MonsterCaptureSim.Models;

public class GameSession
{
    public int CapturesRemaining { get; private set; } = 5;
    public int RunsRemaining { get; private set; } = 3;
    private List<Monster> _capturedMonsters = new List<Monster>();
    public IReadOnlyList<Monster> CapturedMonsters => _capturedMonsters;
    public int TotalPoints => CapturedMonsters.Sum(monster => monster.PointValue);
    public bool PlayerQuit { get; private set; } = false;
    public bool IsGameOver => CapturesRemaining <= 0 || PlayerQuit;

    public bool RecordCaptureAttempt(Monster monster, bool succeeded)
    {
        if (IsGameOver)
        {
            return false;
        }

        CapturesRemaining--;

        if (succeeded)
        {
            _capturedMonsters.Add(monster);
        }

        return true;
    }

    public bool TryUseRun()
    {
        if (RunsRemaining <= 0 || IsGameOver)
        {
            return false;
        }

        RunsRemaining--;
        return true;
    }

    public void Quit()
    {
        PlayerQuit = true;
    }
}
