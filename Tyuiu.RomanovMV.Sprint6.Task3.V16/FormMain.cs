
using System.Drawing;
using System.Text;
using Tyuiu.RomanovMV.Sprint6.Task3.V16.Lib;

namespace Tyuiu.RomanovMV.Sprint6.Task3.V16
{
    public partial class labelTitle_RMV : Form
    {
        private readonly int[,] matrix =
        {{ 14, 1, -3, 1, 10 },
        { 7, -3, 5, -4, 0 },
        { -10, -19, -18, -9, 19 },
        { -2, -2, -16, 2, -17 },
        { -16, 9, 5, -10, 16 }};

        public labelTitle_RMV()
        {
            InitializeComponent();

            dataGridViewMatrix_RMV.Columns.Clear();

            for (int j = 0; j < 5; j++)
            {
                dataGridViewMatrix_RMV.Columns.Add("Column" + j, "Столбец " + (j + 1));
            }

            dataGridViewMatrix_RMV.AllowUserToAddRows = false;
            dataGridViewMatrix_RMV.ReadOnly = true;
            dataGridViewMatrix_RMV.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewMatrix_RMV.RowHeadersVisible = false;

            for (int i = 0; i < 5; i++)
            {
                object[] row = new object[5];

                for (int j = 0; j < 5; j++)
                {
                    row[j] = matrix[i, j];
                }

                dataGridViewMatrix_RMV.Rows.Add(row);
            }

            textBoxResult_RMV.Multiline = true;
            textBoxResult_RMV.ReadOnly = true;
            textBoxResult_RMV.ScrollBars = ScrollBars.Vertical;
            textBoxResult_RMV.WordWrap = false;
            textBoxResult_RMV.Font = new Font("Consolas", 12);
        }

        private void buttonCalculateResult_RMV_Click(object sender, EventArgs e)
        {
            DataService ds = new DataService();
            int[,] result = ds.Calculate(matrix);

            StringBuilder output = new StringBuilder();

            for (int i = 0; i < 5; i++)
            {
                for (int j = 0; j < 5; j++)
                {
                    output.Append($"{result[i, j],5}");
                }

                output.AppendLine();
            }

            textBoxResult_RMV.Text = output.ToString();
        }

        private void buttonHelp_RMV_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 3 выполнил студент группы ИИПБ-26-1 Романов Максим Викторович", "Справочная информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void dataGridViewMatrix_RMV_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
