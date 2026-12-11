using tyuiu.cources.programming.interfaces.Sprint6;
namespace Tyuiu.GusamovMD.Sprint6.Task7.V26.Lib
{
    public class DataService : ISprint6Task7V26
    {
        public int[,] GetMatrix(string path)
        {
            string[] lines = File.ReadAllLines(path);

            char separator = lines[0].Contains(';') ? ';' : ',';

            int rows = lines.Length;

            int[][] data = lines
                .Select(line => line.Split(separator)
                    .Select(value => int.Parse(value.Trim()))
                    .ToArray())
                .ToArray();

            int columns = data[0].Length;

            int[,] matrix = new int[rows, columns];

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < columns; j++)
                {
                    int value = data[i][j];

                    if (j == 1 && value > 5)
                    {
                        value = 222;
                    }

                    matrix[i, j] = value;
                }
            }

            return matrix;
        }
    }
}
