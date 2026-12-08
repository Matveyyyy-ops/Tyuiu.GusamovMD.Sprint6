using Tyuiu.GusamovMD.Sprint6.Task5.V10.Lib;
namespace Tyuiu.GusamovMD.Sprint6.Task5.V10.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void TestMethod1()
        {
            string path = Path.GetTempFileName();

            try
            {
                string[] data =
                {
                    "-13", "-19", "-9,82", "13", "11,49",
                    "-9,71", "3,36", "10", "14,52", "16",
                    "13,66", "0,48", "4,13", "-0,11", "19",
                    "-17,36", "11", "11,28", "-12", "-12,35"
                };

                File.WriteAllLines(path, data);

                double[] expected =
                {
                    -13, -19, -9.82, 13, 11.49,
                    -9.71, 3.36, 10, 14.52, 16,
                    13.66, 0.48, 4.13, -0.11, 19,
                    -17.36, 11, 11.28, -12, -12.35
                };

                DataService service = new DataService();
                double[] actual = service.LoadFromDataFile(path);

                Assert.AreEqual(expected.Length, actual.Length);

                for (int i = 0; i < expected.Length; i++)
                {
                    Assert.AreEqual(expected[i], actual[i], 0.001);
                }
            }
            finally
            {
                File.Delete(path);
            }
        }
    }
}
