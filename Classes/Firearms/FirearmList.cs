using System.IO;
using System.Collections.Generic;
using Weapon.Interface;
namespace Weapon.Classes.Firearms;

public class FirearmList<TFirearm> : List<TFirearm> where TFirearm : class, IFirearm
{
    public void SaveToCsv(string filepath)
    {

        string csvContent = "Name,Damage,Accuracy,Firerate\n";

        foreach (var Firearm in this)
        {
            csvContent +=
                Firearm.Name + "," +
                Firearm.Damage + "," +
                Firearm.Accuracy + "," +
                Firearm.Firerate + "\n";

                File.WriteAllText(filepath, csvContent);
        }
    }


}
