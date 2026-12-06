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

                double y = Math.Sin(x) + (2.0 * x / 3.0) - (Math.Cos(x) * 4.0 * x);

                result[i] = Math.Round(y, 2);
            }

            return result;
        }
    }
}
