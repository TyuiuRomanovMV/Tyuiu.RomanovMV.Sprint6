
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Windows.Forms.DataVisualization.Charting;
using Tyuiu.RomanovMV.Sprint6.Task5.V7.Lib;

namespace Tyuiu.RomanovMV.Sprint6.Task5.V7
{
    public partial class labelTitle_RMV : Form
    {
        private const string InputFilePath = @"C:\Users\max20\source\repos\Tyuiu.RomanovMV.Sprint6\InPutDataFileTask5V7.txt";

        public labelTitle_RMV()
        {
            InitializeComponent();

            ConfigureDataGridView();
            ConfigureChart();

            buttonOpenFile_RMV.Click += buttonOpenFile_RMV_Click;
            buttonCalculateResult_RMV.Click += buttonCalculateResult_RMV_Click;
            buttonHelp_RMV.Click += buttonHelp_RMV_Click;
        }

        private void ConfigureDataGridView()
        {
            dataGridViewResult_RMV.Columns.Clear();

            dataGridViewResult_RMV.Columns.Add("ColumnNumber_RMV", "№");
            dataGridViewResult_RMV.Columns.Add("ColumnValue_RMV", "Значение");

            dataGridViewResult_RMV.AllowUserToAddRows = false;
            dataGridViewResult_RMV.ReadOnly = true;
            dataGridViewResult_RMV.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewResult_RMV.RowHeadersVisible = false;
            dataGridViewResult_RMV.MultiSelect = false;
            dataGridViewResult_RMV.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            dataGridViewResult_RMV.Columns[1].DefaultCellStyle.Format = "F3";
            dataGridViewResult_RMV.Columns[1].DefaultCellStyle.FormatProvider = CultureInfo.GetCultureInfo("ru-RU");
        }

        private void ConfigureChart()
        {
            chartFunction_RMV.Series.Clear();
            chartFunction_RMV.ChartAreas.Clear();
            chartFunction_RMV.Titles.Clear();
            chartFunction_RMV.Legends.Clear();

            ChartArea area = new ChartArea("MainArea");

            area.AxisX.Title = "Порядковый номер";
            area.AxisY.Title = "Значение";
            area.AxisX.Interval = 1;
            area.AxisY.Minimum = 0;

            chartFunction_RMV.ChartAreas.Add(area);

            Series series = new Series("Числа");

            series.ChartType = SeriesChartType.Column;
            series.ChartArea = "MainArea";

            chartFunction_RMV.Series.Add(series);
            chartFunction_RMV.Titles.Add("Числа больше 5");
        }

        private void buttonOpenFile_RMV_Click(object? sender, EventArgs e)
        {
            if (!File.Exists(InputFilePath))
            {
                MessageBox.Show("Файл не найден:\n" + InputFilePath);
                return;
            }

            try
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = "notepad.exe",
                    Arguments = $"\"{InputFilePath}\"",
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка открытия файла: " + ex.Message);
            }
        }

        private void buttonCalculateResult_RMV_Click(object? sender, EventArgs e)
        {
            if (!File.Exists(InputFilePath))
            {
                MessageBox.Show("Файл не найден:\n" + InputFilePath);
                return;
            }

            try
            {
                DataService ds = new DataService();
                double[] values = ds.LoadFromDataFile(InputFilePath);

                dataGridViewResult_RMV.Rows.Clear();
                chartFunction_RMV.Series["Числа"].Points.Clear();

                for (int i = 0; i < values.Length; i++)
                {
                    dataGridViewResult_RMV.Rows.Add(i + 1, values[i]);

                    int pointIndex = chartFunction_RMV.Series["Числа"].Points.AddXY(i + 1, values[i]);
                    DataPoint point = chartFunction_RMV.Series["Числа"].Points[pointIndex];

                    point.Label = values[i].ToString("F3", CultureInfo.GetCultureInfo("ru-RU"));
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка обработки файла: " + ex.Message);
            }
        }

        private void buttonHelp_RMV_Click(object? sender, EventArgs e)
        {
            MessageBox.Show("Таск 6 выполнил студент группы ИИПБ-26-1 Романов Максим Викторович", "Справочная информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}