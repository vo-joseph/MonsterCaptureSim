using System;

namespace MonsterCaptureSim.Models;

public class UncommonMonster(string name) : Monster(name)
{
    public override int CatchRate => 50;
    public override int PointValue => 50;
}