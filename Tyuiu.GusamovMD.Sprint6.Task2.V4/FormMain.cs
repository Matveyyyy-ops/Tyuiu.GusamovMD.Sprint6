using Tyuiu.GusamovMD.Sprint6.Task2.V4.Lib;
namespace Tyuiu.GusamovMD.Sprint6.Task2.V4
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
            textBoxStart.Text = "-5";
            textBoxStop.Text = "5";

            dataGridView1.ColumnCount = 2;
            dataGridView1.Columns[0].Name = "X";
            dataGridView1.Columns[1].Name = "F(X)";

            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                int startValue = Convert.ToInt32(textBoxStart.Text);
                int stopValue = Convert.ToInt32(textBoxStop.Text);

                if (startValue > stopValue)
                {
                    MessageBox.Show(
                        "Начальное значение не может быть больше конечного!"
                    );
                    return;
                }

                DataService ds = new DataService();

                double[] result =
                    ds.GetMassFunction(startValue, stopValue);

                dataGridView1.Rows.Clear();

                for (int i = 0; i < result.Length; i++)
                {
                    int x = startValue + i;

                    dataGridView1.Rows.Add(
                        x,
                        result[i].ToString("F2")
                    );
                }
            }
            catch
            {
                MessageBox.Show("Проверьте правильность введённых значений!");
            }
        }
    }
}
