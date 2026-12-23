using Microsoft.VisualStudio.TestTools.UnitTesting;
using MonsterCaptureSim.Data;
using MonsterCaptureSim.Interfaces;
using MonsterCaptureSim.Models;

namespace MonsterCaptureSim.Tests;

[TestClass]
public class JsonLeaderboardStoreTests
{
    [TestMethod]
    public async Task LoadLeaderboardAsync_WhenFileMissing_ReturnsEmptyList()
    {
        // Arrange
        string filePath = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString()) + ".json";
        ILeaderboardStore leaderboardStore = new JsonLeaderboardStore(filePath);

        // Act
        List<LeaderboardEntry> testList = await leaderboardStore.LoadLeaderboardAsync();

        // Assert
        Assert.IsEmpty(testList);

        // Clean up
        File.Delete(filePath);
    }

    [TestMethod]
    public async Task LoadLeaderboardAsync_WhenOneEntrySaved_ReturnsOneEntry()
    {
        // Arrange
        string filePath = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString()) + ".json";
        ILeaderboardStore leaderboardStore = new JsonLeaderboardStore(filePath);
        await leaderboardStore.SaveLeaderboardEntryAsync(new LeaderboardEntry("Tester", 100));

        // Act
        List<LeaderboardEntry> testList = await leaderboardStore.LoadLeaderboardAsync();

        // Assert
        Assert.HasCount(1, testList);
        
        // Clean up
        File.Delete(filePath);
    }

    [TestMethod]
    public async Task LoadLeaderboardAsync_WhenOneEntrySaved_ReturnsSavedPlayerName()
    {
        // Arrange
        string filePath = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString()) + ".json";
        ILeaderboardStore leaderboardStore = new JsonLeaderboardStore(filePath);
        await leaderboardStore.SaveLeaderboardEntryAsync(new LeaderboardEntry("Tester", 100));

        // Act
        List<LeaderboardEntry> testList = await leaderboardStore.LoadLeaderboardAsync();

        // Assert
        Assert.AreEqual("Tester", testList[0].PlayerName);
        
        // Clean up
        File.Delete(filePath);
    }

    [TestMethod]
    public async Task SaveLeaderboardEntryAsync_WhenCalled_ReturnsTrue()
    {
        // Arrange
        string filePath = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString()) + ".json";
        ILeaderboardStore leaderboardStore = new JsonLeaderboardStore(filePath);

        // Act
        bool success = await leaderboardStore.SaveLeaderboardEntryAsync(new LeaderboardEntry("Tester", 100));

        // Assert
        Assert.IsTrue(success);
        
        // Clean up
        File.Delete(filePath);
    }

    [TestMethod]
    public async Task SaveLeaderboardEntryAsync_WhenCalled_CreatesFile()
    {
        // Arrange
        string filePath = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString()) + ".json";
        ILeaderboardStore leaderboardStore = new JsonLeaderboardStore(filePath);

        // Act
        await leaderboardStore.SaveLeaderboardEntryAsync(new LeaderboardEntry("Tester", 100));

        // Assert
        Assert.IsTrue(File.Exists(filePath));
        
        // Clean up
        File.Delete(filePath);
    }
}
