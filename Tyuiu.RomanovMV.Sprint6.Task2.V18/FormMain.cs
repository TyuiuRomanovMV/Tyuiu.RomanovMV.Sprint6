
using Tyuiu.RomanovMV.Sprint6.Task2.V18.Lib;

namespace Tyuiu.RomanovMV.Sprint6.Task2.V18
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();

            dataGridViewResult_RMV.Columns.Clear();
            dataGridViewResult_RMV.Columns.Add("ColumnX_RMV", "X");
            dataGridViewResult_RMV.Columns.Add("ColumnFx_RMV", "F(X)");

            dataGridViewResult_RMV.AllowUserToAddRows = false;
            dataGridViewResult_RMV.ReadOnly = true;
            dataGridViewResult_RMV.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewResult_RMV.RowHeadersVisible = false;
            dataGridViewResult_RMV.MultiSelect = false;
            dataGridViewResult_RMV.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            dataGridViewResult_RMV.Columns[1].DefaultCellStyle.Format = "F2";
            dataGridViewResult_RMV.Columns[1].DefaultCellStyle.FormatProvider = System.Globalization.CultureInfo.GetCultureInfo("ru-RU");

            textBoxStartVariable_RMV.Text = "-5";
            textBoxStopVariable_RMV.Text = "5";
        }

        private void buttonCalculateResult_RMV_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(textBoxStartVariable_RMV.Text, out int s1) ||
        !int.TryParse(textBoxStopVariable_RMV.Text, out int s2))
            {
                MessageBox.Show("Введите корректные числовые значения!");
                return;
            }

            if (s1 > s2)
            {
                MessageBox.Show("Начало диапазона не может быть больше конца!");
                return;
            }

            DataService ds = new DataService();
            double[] values = ds.GetMassFunction(s1, s2);

            dataGridViewResult_RMV.Rows.Clear();

            for (int i = 0; i < values.Length; i++)
            {
                dataGridViewResult_RMV.Rows.Add(s1 + i, values[i]);
            }
        }

        private void buttonHelp_RMV_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 2 выполнил студент группы ИИПБ-26-1 Романов Максим Викторович", "Справочная информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
