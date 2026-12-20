using System;
using MonsterCaptureSim.Interfaces;
using MonsterCaptureSim.Models;

namespace MonsterCaptureSim.Tests;

public class FakeCaptureRoller(bool willSucceed) : ICaptureRoller
{
    public bool AttemptCapture(Monster monster)
    {
        return willSucceed;
    }
}
