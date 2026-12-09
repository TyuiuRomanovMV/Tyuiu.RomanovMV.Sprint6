

using System.Text;

namespace Tyuiu.RomanovMV.Sprint6.Task1.V3
{
    public partial class labelTitle_RMV : Form
    {
        public labelTitle_RMV()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void buttonHelp_RMV_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 1 выполнил студент группы ИИПБ-26-1 Романов Максим Викторович", "Справочная информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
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

            StringBuilder result = new StringBuilder();

            result.AppendLine("+--------+---------+");
            result.AppendLine($"|{"x".PadLeft(4).PadRight(8)}|{"f(x)".PadLeft(2).PadRight(9)}|");
            result.AppendLine("+--------+---------+");

            for (int x = s1; x <= s2; x++)
            {
                double y = 5 - 3 * x +
                           (1 + Math.Sin(x)) / (2 * x - 0.5);

                result.AppendLine($"|{x,8}|{y,9:F2}|");
            }

            result.AppendLine("+--------+---------+");

            textBoxResult_RMV.Text = result.ToString();
        }

        private void textBoxStartVariable_RMV_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
