using System;

namespace MonsterCaptureSim.Models;

public abstract class Monster(string name)
{
    public string Name { get; } = name;
    public abstract int CatchRate { get; }
    public abstract int PointValue { get; }

    public virtual string GetInfo()
    {
        return $"This is a {Name}! I heard {CatchRate}% of people can catch it!";
    }
}
