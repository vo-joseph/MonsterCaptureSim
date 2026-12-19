using System;

using MonsterCaptureSim.Models;

namespace MonsterCaptureSim.Interfaces;

public interface ICaptureRoller
{
    public bool AttemptCapture(Monster monster);
}
