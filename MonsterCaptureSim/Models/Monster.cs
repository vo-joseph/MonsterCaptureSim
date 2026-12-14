using System;

namespace MonsterCaptureSim.Models;

public abstract class Monster(string name)
{
    private readonly string Name = name;
    public abstract int CatchRate { get; }
    public abstract int PointValue { get; }

    public virtual string GetInfo()
    {
        return $"This is a {Name}! I heard {CatchRate}% of people can catch it!";
    }
}
