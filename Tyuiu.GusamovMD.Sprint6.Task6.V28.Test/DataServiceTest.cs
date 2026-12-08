using Tyuiu.GusamovMD.Sprint6.Task6.V28.Lib;
namespace Tyuiu.GusamovMD.Sprint6.Task6.V28.Test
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
                File.WriteAllLines(path, new string[]
                {
                    "kvrwY jVdRV wFr1YaZtHI AJuvHYzIfi",
                    "WfmrpQjAze gt1OC XuLENkL 1 oqCuXN",
                    "1G YebQ BV ypiUHFJ eAezSXF aPIjKF",
                    "wWQ M 1txrhBXm эквалайзер PvLqtMALPm",
                    "2COZQ Qxv HbJcPW wWAVEuNB aidoqRW"
                });

                DataService service = new DataService();

                string result = service.CollectTextFromFile(path);

                Assert.AreEqual(
                    "wFr1YaZtHI 1 eAezSXF эквалайзер wWAVEuNB",
                    result);
            }
            finally
            {
                File.Delete(path);
            }
        }
    }
}
