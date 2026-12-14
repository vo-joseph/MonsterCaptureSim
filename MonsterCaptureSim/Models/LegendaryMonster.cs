using System;

namespace MonsterCaptureSim.Models;

public class LegendaryMonster(string name) : Monster(name)
{
    public override int CatchRate => 1;
    public override int PointValue => 200;
}
