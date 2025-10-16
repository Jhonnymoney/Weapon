using System.Globalization;

namespace Weapon.Classes.Firearms;

public static class LoadCsvFirearm
{
    public static Dictionary<string, (int Damage, double Accuracy, double Firerate)> LoadFromCsv(string path)
    {
        var dictionary = new Dictionary<string, (int, double, double)>();
        var lines = File.ReadAllLines(path);
        //Load data from the csv file to be applied
        for (int i = 1; i < lines.Length; i++)
        {
            var spacing = lines[i].Split(',');
            if (spacing.Length < 4) continue;

            string name = spacing[0].Trim();
            int damage = int.Parse(spacing[1].Trim());
            double accuracy = double.Parse(spacing[2].Trim(), CultureInfo.InvariantCulture);
            double firerate = double.Parse(spacing[3].Trim(), CultureInfo.InvariantCulture);

            dictionary[name] = (damage, accuracy, firerate);
        }

        return dictionary;
    }
}
