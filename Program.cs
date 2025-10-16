using Weapon.Classes.Firearms;
using Weapon.Interface;
namespace Weapon;

class Program
{
    static void Main(string[] args)
    {
        
        var stats = LoadCsvFirearm.LoadFromCsv("FirearmsList.csv");

        
        var firearms = new FirearmList<IFirearm>
        {
            new Ak47(stats),
            new M16(stats),
            new P90(stats)
        };

        // Show each stat for each firearm
        foreach (var gun in firearms)
        {
            Console.WriteLine($"{gun.Name}: Damage={gun.Damage}, Accuracy={gun.Accuracy}, Firerate={gun.Firerate}");
        }

        // This is to save to a csv file for easy editing in the future
        firearms.SaveToCsv("FirearmsList.csv");
        Console.WriteLine("CSV exported successfully!");
    }
}

