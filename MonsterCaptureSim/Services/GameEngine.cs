using System;

using MonsterCaptureSim.Models;
using MonsterCaptureSim.Interfaces;

namespace MonsterCaptureSim.Services;

public class GameEngine(IEncounterGenerator encounterGenerator, ICaptureRoller captureRoller)
{
    public GameSession CurrentSession { get; } = new GameSession();
    public Monster? CurrentMonster { get; private set; } = null;

    public Monster StartEncounter()
    {
        CurrentMonster = encounterGenerator.GenerateEncounter();
        return CurrentMonster;
    }

    public bool TryCaptureCurrentMonster()
    {
        if (CurrentMonster == null || CurrentSession.IsGameOver)
        {
            return false;
        }

        bool isCaptured = captureRoller.AttemptCapture(CurrentMonster);
        CurrentSession.RecordCaptureAttempt(CurrentMonster, isCaptured);

        return isCaptured;
    }

    public bool Run()
    {
        return CurrentSession.TryUseRun();
    }

    public void Quit()
    {
        CurrentSession.Quit();
    }
}
