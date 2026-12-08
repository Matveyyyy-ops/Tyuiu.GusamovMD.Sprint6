using tyuiu.cources.programming.interfaces.Sprint6;
namespace Tyuiu.GusamovMD.Sprint6.Task6.V28.Lib
{
    public class DataService : ISprint6Task6V28
    {
        public string CollectTextFromFile(string path)
        {
            string[] lines = File.ReadAllLines(path);
            List<string> result = new List<string>();

            foreach (string line in lines)
            {
                string[] words = line.Split(
                    (char[])null,
                    StringSplitOptions.RemoveEmptyEntries);

                if (words.Length >= 2)
                {
                    result.Add(words[words.Length - 2]);
                }
            }

            return string.Join(" ", result);
        }
    }
}
