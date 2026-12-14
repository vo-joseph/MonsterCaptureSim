using System;

namespace MonsterCaptureSim.Models;

public class RareMonster(string name) : Monster(name)
{
    public override int CatchRate => 25;
    public override int PointValue => 75;
}