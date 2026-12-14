

using System.Drawing;
using System.Globalization;
using System.IO;
using System.Text;
using System.Windows.Forms.DataVisualization.Charting;
using Tyuiu.RomanovMV.Sprint6.Task4.V12.Lib;



namespace Tyuiu.RomanovMV.Sprint6.Task4.V12
{
    public partial class labelTitle_RMV : Form
    {
        public labelTitle_RMV()
        {
            InitializeComponent();

            textBoxStartVariable_RMV.Text = "-5";
            textBoxStopVariable_RMV.Text = "5";

            textBoxResult_RMV.Multiline = true;
            textBoxResult_RMV.ReadOnly = true;
            textBoxResult_RMV.ScrollBars = ScrollBars.Vertical;
            textBoxResult_RMV.WordWrap = false;
            textBoxResult_RMV.Font = new Font("Consolas", 11);

            ConfigureChart();
        }
        private void chartFunction_RMV_Click(object sender, EventArgs e)
        {

        }
        private void ConfigureChart()
        {
            chartFunction_RMV.Series.Clear();
            chartFunction_RMV.ChartAreas.Clear();
            chartFunction_RMV.Titles.Clear();
            chartFunction_RMV.Legends.Clear();

            ChartArea area = new ChartArea("MainArea");

            area.AxisX.Title = "Ось X";
            area.AxisY.Title = "Ось Y";

            area.AxisX.Interval = 1;

            area.AxisX.MajorGrid.LineColor = Color.Gray;
            area.AxisY.MajorGrid.LineColor = Color.Gray;

            chartFunction_RMV.ChartAreas.Add(area);

            Series series = new Series("F(x)");

            series.ChartType = SeriesChartType.Spline;
            series.BorderWidth = 2;
            series.ChartArea = "MainArea";

            chartFunction_RMV.Series.Add(series);

            chartFunction_RMV.Titles.Add("График функции F(x)");
        }
        private void buttonCalculateResult_RMV_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(textBoxStartVariable_RMV.Text, out int s1) ||
                !int.TryParse(textBoxStopVariable_RMV.Text, out int s2))
            {
                MessageBox.Show("Введите корректные числовые значения");
                return;
            }

            if (s1 > s2)
            {
                MessageBox.Show("Начало диапазона не может быть больше конца");
                return;
            }

            DataService ds = new DataService();
            double[] values = ds.GetMassFunction(s1, s2);

            StringBuilder result = new StringBuilder();

            var culture = CultureInfo.GetCultureInfo("ru-RU");

            chartFunction_RMV.Series["F(x)"].Points.Clear();

            for (int i = 0; i < values.Length; i++)
            {
                int x = s1 + i;

                result.AppendLine(values[i].ToString("F2", culture));

                chartFunction_RMV.Series["F(x)"].Points.AddXY(x, values[i]);
            }

            textBoxResult_RMV.Text = result.ToString();
            chartFunction_RMV.ChartAreas["MainArea"].AxisX.Interval = 1;
        }
        private void buttonSave_RMV_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBoxResult_RMV.Text))
            {
                MessageBox.Show("Сначала выполните расчёт!");
                return;
            }

            string path = Path.Combine(Path.GetTempPath(), "OutPutFileTask4V12.txt");

            try
            {
                File.WriteAllText(path, textBoxResult_RMV.Text, Encoding.UTF8);

                MessageBox.Show("Файл успешно сохранён!\n" + path, "Сохранение", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка сохранения файла: " + ex.Message);
            }
        }
        private void buttonHelp_RMV_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 4 выполнил студент группы ИИПБ-26-1 Романов Максим Викторович", "Справочная информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
