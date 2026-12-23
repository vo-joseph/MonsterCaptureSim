using System;
using System.Text.Json;
using MonsterCaptureSim.Interfaces;
using MonsterCaptureSim.Models;

namespace MonsterCaptureSim.Data;

public class JsonLeaderboardStore(string filePath) : ILeaderboardStore
{
    public async Task<List<LeaderboardEntry>> LoadLeaderboardAsync()
    {
        if (!File.Exists(filePath))
        {
            return new List<LeaderboardEntry>();
        }
        string text = await File.ReadAllTextAsync(filePath);
        return JsonSerializer.Deserialize<List<LeaderboardEntry>>(text) ?? new List<LeaderboardEntry>();

    }

    public async Task<bool> SaveLeaderboardEntryAsync(LeaderboardEntry leaderboardEntry)
    {
        try
        {
            List<LeaderboardEntry> leaderboardEntries = await LoadLeaderboardAsync();
            leaderboardEntries.Add(leaderboardEntry);
            JsonSerializerOptions jsonSerializerOptions = new JsonSerializerOptions { WriteIndented = true};
            await File.WriteAllTextAsync(filePath, JsonSerializer.Serialize(leaderboardEntries, jsonSerializerOptions));
            return true;
        }
        catch (IOException)
        {
            return false;
        }
        catch (JsonException)
        {
            return false;
        }
    }
}
