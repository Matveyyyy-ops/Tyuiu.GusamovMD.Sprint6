using Tyuiu.GusamovMD.Sprint6.Task7.V26.Lib;
using System.IO;
using System.Windows.Forms;
namespace Tyuiu.GusamovMD.Sprint6.Task7.V26
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        private void buttonOpenFile_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();

            openFileDialog.Filter = "Текстовые файлы (*.txt)|*.txt";

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    DataService service = new DataService();

                    int[,] matrix = service.GetMatrix(openFileDialog.FileName);

                    dataGridViewIn.Rows.Clear();
                    dataGridViewOut.Rows.Clear();

                    dataGridViewIn.Columns.Clear();
                    dataGridViewOut.Columns.Clear();

                    int rows = matrix.GetLength(0);
                    int columns = matrix.GetLength(1);

                    for (int j = 0; j < columns; j++)
                    {
                        dataGridViewIn.Columns.Add("col" + j, "Столбец " + (j + 1));
                        dataGridViewOut.Columns.Add("out" + j, "Столбец " + (j + 1));
                    }

                    for (int i = 0; i < rows; i++)
                    {
                        object[] row = new object[columns];

                        for (int j = 0; j < columns; j++)
                        {
                            row[j] = matrix[i, j];
                        }

                        dataGridViewIn.Rows.Add(row);
                        dataGridViewOut.Rows.Add(row);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка: " + ex.Message);
                }
            }
        }
    }
}