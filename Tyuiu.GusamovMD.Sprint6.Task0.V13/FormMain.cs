using Tyuiu.GusamovMD.Sprint6.Task0.V13.Lib;
namespace Tyuiu.GusamovMD.Sprint6.Task0.V13
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
            textBoxVarX.Text = "3";
        }
        private void buttonDone_Click(object sender, EventArgs e)
        {
            try
            {
                int x = Convert.ToInt32(textBoxVarX.Text);

                if (x * x - 1 == 0)
                {
                    MessageBox.Show("Знаменатель не может быть равен нулю!");
                    return;
                }

                DataService ds = new DataService();

                double result = ds.Calculate(x);

                textBoxResult.Text = result.ToString("F3");
            }
            catch
            {
                MessageBox.Show("Введите корректное число!");
            }
        }
    }
}
