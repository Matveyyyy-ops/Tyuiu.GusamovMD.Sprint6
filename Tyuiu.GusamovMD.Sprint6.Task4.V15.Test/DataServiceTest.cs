using Tyuiu.GusamovMD.Sprint6.Task4.V15.Lib;
namespace Tyuiu.GusamovMD.Sprint6.Task4.V15.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidGetMassFunction()
        {
            DataService ds = new DataService();

            double[] wait = new double[]
            {
                -12.18,
                16.03,
                18.87,
                4.96,
                -9.99,
                -2.00,
                2.16,
                -7.54,
                -22.76,
                -20.45,
                7.77
            };

            double[] res = ds.GetMassFunction(-5, 5);

            CollectionAssert.AreEqual(wait, res);
        }
    }
}
