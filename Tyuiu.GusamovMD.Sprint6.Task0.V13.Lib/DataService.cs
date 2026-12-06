using tyuiu.cources.programming.interfaces.Sprint6;
namespace Tyuiu.GusamovMD.Sprint6.Task0.V13.Lib
{
    public class DataService : ISprint6Task0V13
    {
        public double Calculate(int x)
        {
            double res = ((double)x * (double)x * (double)x) / (((double)x * (double)x) - 1);
            return Math.Round(res, 3);
        }
    }
}
