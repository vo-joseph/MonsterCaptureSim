using System;

namespace MonsterCaptureSim.Models;

public class LeaderboardEntry(string playerName, int score)
{
    public string PlayerName { get; } = playerName;
    public int Score { get; } = score;
}
