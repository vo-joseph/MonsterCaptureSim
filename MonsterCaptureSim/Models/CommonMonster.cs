using System;

namespace MonsterCaptureSim.Models;

public class CommonMonster(string name) : Monster(name)
{
    public override int CatchRate => 75;
    public override int PointValue => 25;
}
