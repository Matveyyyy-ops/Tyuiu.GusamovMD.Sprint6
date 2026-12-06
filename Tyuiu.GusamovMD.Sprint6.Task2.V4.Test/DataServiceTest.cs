using Tyuiu.GusamovMD.Sprint6.Task2.V4.Lib;
namespace Tyuiu.GusamovMD.Sprint6.Task2.V4.Test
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
                -15.60,
                -12.35,
                -10.72,
                -8.88,
                -2.16,
                3.25,
                6.64,
                10.30,
                16.17,
                28.10,
                38.41
            };

            double[] res = ds.GetMassFunction(-5, 5);

            CollectionAssert.AreEqual(wait, res);
        }
    }
}
