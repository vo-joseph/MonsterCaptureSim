using System.Diagnostics.Contracts;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using MonsterCaptureSim.Models;
using MonsterCaptureSim.Services;

namespace MonsterCaptureSim.Tests;

[TestClass]
public class GameEngineTests
{
    private GameEngine CreateStartupEngine(bool rollerSetting)
    {
        Monster testMonster = new CommonMonster("TesterMonster");
        FakeEncounterGenerator fakeEncounterGenerator = new FakeEncounterGenerator(testMonster);
        FakeCaptureRoller fakeCaptureRoller = new FakeCaptureRoller(rollerSetting);
        GameEngine gameEngine = new GameEngine(fakeEncounterGenerator, fakeCaptureRoller);
        gameEngine.StartEncounter();

        return gameEngine;
    }

    [TestMethod]
    public void TryCaptureCurrentMonster_WhenRollSucceeds_ReturnsTrue()
    {
        // Arrange 
        GameEngine gameEngine = CreateStartupEngine(true);

        // Act
        bool success = gameEngine.TryCaptureCurrentMonster();

        // Assert 
        Assert.IsTrue(success);
    }

    [TestMethod]
    public void TryCaptureCurrentMonster_WhenRollSucceeds_AddsMonsterToSession()
    {
        // Arrange 
        GameEngine gameEngine = CreateStartupEngine(true);

        // Act
        gameEngine.TryCaptureCurrentMonster();

        // Assert
        Assert.AreEqual(1, gameEngine.CurrentSession.CapturedMonsters.Count);
    }

    [TestMethod]
    public void TryCaptureCurrentMonster_WhenRollSucceeds_UsesOneAttempt()
    {
        // Arrange 
        GameEngine gameEngine = CreateStartupEngine(true);

        // Act
        gameEngine.TryCaptureCurrentMonster();

        // Assert
        Assert.AreEqual(4, gameEngine.CurrentSession.CapturesRemaining);
    }

    [TestMethod]
    public void TryCaptureCurrentMonster_WhenRollFails_ReturnsFalse()
    {
        // Arrange 
        GameEngine gameEngine = CreateStartupEngine(false);

        // Act
        bool failure = gameEngine.TryCaptureCurrentMonster();

        // Assert
        Assert.IsFalse(failure);
    }

    [TestMethod]
    public void TryCaptureCurrentMonster_WhenRollFails_UsesAttempt()
    {
        // Arrange 
        GameEngine gameEngine = CreateStartupEngine(false);

        // Act
        gameEngine.TryCaptureCurrentMonster();

        // Assert
        Assert.AreEqual(4, gameEngine.CurrentSession.CapturesRemaining);
    }

    [TestMethod]
    public void TryCaptureCurrentMonster_WhenRollFails_AddsNoMonsterToSession()
    {
        // Arrange 
        GameEngine gameEngine = CreateStartupEngine(false);

        // Act
        gameEngine.TryCaptureCurrentMonster();

        // Assert
        Assert.AreEqual(0, gameEngine.CurrentSession.CapturedMonsters.Count);
    }

    [TestMethod]
    public void Run_WhenNoRunsLeft_ReturnsFalse()
    {
        // Arrange
        GameEngine gameEngine = CreateStartupEngine(true);
        gameEngine.Run();
        gameEngine.Run();
        gameEngine.Run();

        // Act
        bool failure = gameEngine.Run();

        // Assert
        Assert.IsFalse(failure);
    }

    [TestMethod]
    public void Run_UsesOneRunAttempt()
    {
        // Arrange
        GameEngine gameEngine = CreateStartupEngine(true);
        
        // Act
        gameEngine.Run();

        // Assert
        Assert.AreEqual(2, gameEngine.CurrentSession.RunsRemaining);
    }
}
