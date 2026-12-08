using System.Globalization;
using tyuiu.cources.programming.interfaces.Sprint6;
namespace Tyuiu.GusamovMD.Sprint6.Task5.V10.Lib
{
    public class DataService : ISprint6Task5V10
    {
        public double[] LoadFromDataFile(string path)
        {
            string[] lines = File.ReadAllLines(path);

            double[] result = lines
                .Where(line => !string.IsNullOrWhiteSpace(line))
                .Select(line =>
                {
                    double value;

                    if (!double.TryParse(
                        line,
                        NumberStyles.Float,
                        CultureInfo.GetCultureInfo("ru-RU"),
                        out value))
                    {
                        value = double.Parse(
                            line,
                            CultureInfo.InvariantCulture);
                    }

                    return Math.Round(value, 3);
                })
                .Where(value => value != 0)
                .ToArray();

            return result;
        }
    }
}
