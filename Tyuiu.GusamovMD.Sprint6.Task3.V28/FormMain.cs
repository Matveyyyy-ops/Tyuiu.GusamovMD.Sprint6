using Tyuiu.GusamovMD.Sprint6.Task3.V28.Lib;
namespace Tyuiu.GusamovMD.Sprint6.Task3.V28
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
            dataGridView1.ColumnCount = 5;

            for (int i = 0; i < 5; i++)
            {
                dataGridView1.Columns[i].Name = "Столбец " + (i + 1);
            }
            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            int[,] matrix =
           {
                { -9, 8, 9, 16, -18 },
                { -13, -11, -20, -15, 9 },
                { 18, 13, -12, -15, -11 },
                { 10, -2, 19, -4, -10 },
                { 6, -20, -4, 13, -14 }
            };

            DataService ds = new DataService();

            int[,] result = ds.Calculate(matrix);

            dataGridView1.Rows.Clear();

            for (int i = 0; i < 5; i++)
            {
                object[] row = new object[5];

                for (int j = 0; j < 5; j++)
                {
                    row[j] = result[i, j];
                }

                dataGridView1.Rows.Add(row);

            }
        }
    }
}
