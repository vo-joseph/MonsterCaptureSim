using System;
using MonsterCaptureSim.Models;

namespace MonsterCaptureSim.Interfaces;

public interface ILeaderboardStore
{
    Task<List<LeaderboardEntry>> LoadLeaderboardAsync();
    Task<bool> SaveLeaderboardEntryAsync(LeaderboardEntry leaderboardEntry);
}
