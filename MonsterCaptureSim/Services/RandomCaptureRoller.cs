using System;

using MonsterCaptureSim.Models;
using MonsterCaptureSim.Interfaces;

namespace MonsterCaptureSim.Services;

public class RandomCaptureRoller(Random random) : ICaptureRoller
{
    public bool AttemptCapture(Monster monster)
    {
        return random.Next(1, 101) <= monster.CatchRate;
    }
}
