using Tyuiu.GusamovMD.Sprint6.Task6.V28.Lib;
namespace Tyuiu.GusamovMD.Sprint6.Task6.V28
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }
        private void buttonOpenFile_Click(object sender, EventArgs e)
        {
            openFileDialogTask.Filter = "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*";
            openFileDialogTask.FileName = "InPutFileTask6V28.txt";

            if (openFileDialogTask.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    string path = openFileDialogTask.FileName;

                    textBoxIn.Text = File.ReadAllText(path);

                    DataService service = new DataService();

                    textBoxOut.Text = service.CollectTextFromFile(path);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Ошибка: " + ex.Message,
                        "Ошибка",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
        }
    }
}
