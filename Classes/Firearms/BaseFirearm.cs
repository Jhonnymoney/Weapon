using Weapon.Interface;
using System.Collections.Generic;
using System;
namespace Weapon.Classes.Firearms;


public class BaseFirearm: IFirearm
{
    public string Name {get;}
    public int Damage {get;}
    public double Accuracy {get;}
    public double Firerate {get;}
    protected BaseFirearm(string name, Dictionary<string, (int Damage, double Accuracy, double Firerate)> stats)
    {
        Name = name;
        var s = stats[name];
        Damage = s.Damage;
        Accuracy = s.Accuracy;
        Firerate = s.Firerate;

    }
}
