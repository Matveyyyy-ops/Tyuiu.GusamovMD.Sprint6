using tyuiu.cources.programming.interfaces.Sprint6;
namespace Tyuiu.GusamovMD.Sprint6.Task2.V4.Lib
{
    public class DataService : ISprint6Task2V4
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            int len = stopValue - startValue + 1;
            double[] result = new double[len];

            for (int i = 0; i < len; i++)
            {
                int x = startValue + i;

                double denominator = Math.Sin(x) + 2;

                if (denominator == 0)
                {
                    result[i] = 0;
                }
                else
                {
                    double y = ((5 * x + 2.5) / denominator) + 2 * x + 2;

                    result[i] = Math.Round(y, 2);
                }
            }

            return result;
        }
    }
}
