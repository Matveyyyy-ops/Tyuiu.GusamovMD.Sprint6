using tyuiu.cources.programming.interfaces.Sprint6;
namespace Tyuiu.GusamovMD.Sprint6.Task4.V15.Lib
{
    public class DataService : ISprint6Task4V15
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            int len = stopValue - startValue + 1;
            double[] result = new double[len];

            for (int i = 0; i < len; i++)
            {
                int x = startValue + i;

                double denominator = x + 1.2;

                if (denominator == 0)
                {
                    result[i] = 0;
                }
                else
                {
                    double y = Math.Sin(x) / denominator
                               + Math.Cos(x) * 7 * x - 2;

                    result[i] = Math.Round(y, 2);
                }
            }

            return result;
        }
    }
}
