using System.Windows.Forms.VisualStyles;
using Tyuiu.GusamovMD.Sprint6.Task1.V16.Lib;
namespace Tyuiu.GusamovMD.Sprint6.Task1.V16
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
            textBoxStart.Text = "-5";
            textBoxStop.Text = "5";
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                int startValue = Convert.ToInt32(textBoxStart.Text);
                int stopValue = Convert.ToInt32(textBoxStop.Text);

                if (startValue > stopValue)
                {
                    MessageBox.Show("Начальное значение не может быть больше конечного!");
                    return;
                }

                DataService ds = new DataService();

                double[] result = ds.GetMassFunction(startValue, stopValue);

                textBoxResult.Clear();

                for (int i = 0; i < result.Length; i++)
                {
                    int x = startValue + i;

                    textBoxResult.AppendText(
                    "F(" + x + ") = " +
                    result[i].ToString("F2") +
                    Environment.NewLine
                    );
                }

            }
            catch
            {
                MessageBox.Show("Проверьте введённые значения!");
            }
        }
    }
}
