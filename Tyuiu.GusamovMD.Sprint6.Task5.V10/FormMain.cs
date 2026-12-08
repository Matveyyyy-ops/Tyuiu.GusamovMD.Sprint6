using System.Drawing.Drawing2D;
using System.Globalization;
using Tyuiu.GusamovMD.Sprint6.Task5.V10.Lib;
namespace Tyuiu.GusamovMD.Sprint6.Task5.V10
{
    public partial class FormMain : Form
    {
        private double[] values = Array.Empty<double>();
        public FormMain()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            dataGridViewNums.ColumnCount = 2;
            dataGridViewNums.Columns[0].Name = "№";
            dataGridViewNums.Columns[1].Name = "Значение";

            dataGridViewNums.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dataGridViewNums.ReadOnly = true;
            dataGridViewNums.AllowUserToAddRows = false;
        }
        private void buttonLoadFile_Click(object sender, EventArgs e)
        {
            string path = Path.Combine(
                Application.StartupPath,
                "InPutFileTask5V10.txt");

            if (!File.Exists(path))
            {
                MessageBox.Show(
                    "Файл InPutFileTask5V10.txt не найден!",
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return;
            }

            try
            {
                DataService service = new DataService();
                values = service.LoadFromDataFile(path);

                dataGridViewNums.Rows.Clear();

                for (int i = 0; i < values.Length; i++)
                {
                    dataGridViewNums.Rows.Add(
                        i + 1,
                        values[i].ToString(
                            "F3",
                            CultureInfo.GetCultureInfo("ru-RU")));
                }

                panelGraph.Invalidate();

                MessageBox.Show(
                    "Данные успешно загружены!",
                    "Успех",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ошибка при загрузке файла: " + ex.Message,
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void panelGraph_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(Color.White);
            g.SmoothingMode = SmoothingMode.AntiAlias;

            if (values.Length == 0)
            {
                g.DrawString(
                    "Загрузите данные",
                    new Font("Arial", 12),
                    Brushes.Gray,
                    20,
                    20);

                return;
            }

            int left = 55;
            int right = panelGraph.Width - 20;
            int top = 45;
            int bottom = panelGraph.Height - 40;

            if (right <= left || bottom <= top)
                return;

            double maxValue = 1;

            foreach (double value in values)
            {
                maxValue = Math.Max(maxValue, Math.Abs(value));
            }

            maxValue = Math.Ceiling(maxValue);

            using (Pen gridPen = new Pen(Color.LightGray, 1))
            using (Pen axisPen = new Pen(Color.Black, 2))
            using (Pen graphPen = new Pen(Color.Blue, 2))
            using (Brush pointBrush = new SolidBrush(Color.Red))
            using (Font font = new Font("Arial", 8))
            {
                // Заголовок
                g.DrawString(
                    "Диаграмма значений",
                    new Font("Arial", 11, FontStyle.Bold),
                    Brushes.Black,
                    left,
                    10);

                // Горизонтальная сетка
                for (int i = 0; i <= 4; i++)
                {
                    int y = top + i * (bottom - top) / 4;

                    g.DrawLine(gridPen, left, y, right, y);

                    double labelValue = maxValue -
                        i * maxValue / 2.0;

                    g.DrawString(
                        labelValue.ToString("F1"),
                        font,
                        Brushes.Black,
                        5,
                        y - 8);
                }

                // Вертикальная ось
                g.DrawLine(axisPen, left, top, left, bottom);

                // Горизонтальная ось
                int zeroY = (top + bottom) / 2;
                g.DrawLine(axisPen, left, zeroY, right, zeroY);

                PointF[] points = new PointF[values.Length];

                for (int i = 0; i < values.Length; i++)
                {
                    float x = left;

                    if (values.Length > 1)
                    {
                        x = left + i * (right - left) /
                            (float)(values.Length - 1);
                    }

                    float y = top +
                        (float)((maxValue - values[i]) /
                        (2 * maxValue) * (bottom - top));

                    points[i] = new PointF(x, y);

                    g.DrawString(
                        (i + 1).ToString(),
                        font,
                        Brushes.Black,
                        x - 5,
                        bottom + 8);
                }

                // Линия графика
                if (points.Length > 1)
                {
                    g.DrawLines(graphPen, points);
                }

                // Точки графика
                foreach (PointF point in points)
                {
                    g.FillEllipse(
                        pointBrush,
                        point.X - 4,
                        point.Y - 4,
                        8,
                        8);
                }
            }
        }
    }
}
