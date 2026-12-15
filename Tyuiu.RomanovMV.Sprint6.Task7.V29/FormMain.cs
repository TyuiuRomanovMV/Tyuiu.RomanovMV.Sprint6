
using System;
using System.IO;
using System.Drawing;
using System.Windows.Forms;
using Tyuiu.RomanovMV.Sprint6.Task7.V29.Lib;

namespace Tyuiu.RomanovMV.Sprint6.Task7.V29
{
    public partial class labelTitle_RMV : Form
    {
        private ToolTip toolTipButtons = new ToolTip();

        private int[,]? sourceMatrix = null;
        private int[,]? resultMatrix = null;

        private DataService ds = new DataService();

        public labelTitle_RMV()
        {
            InitializeComponent();

            // Настройка подсказок
            toolTipButtons.AutoPopDelay = 5000;
            toolTipButtons.InitialDelay = 500;
            toolTipButtons.ReshowDelay = 100;
            toolTipButtons.ShowAlways = true;

            toolTipButtons.SetToolTip(
                buttonOpenFile_RMV,
                "«Открыть файл» — открыть файл для обработки данных в формате CSV.");

            toolTipButtons.SetToolTip(
                buttonCalculateResult_RMV,
                "«Выполнить» — выполнить обработку данных.");

            toolTipButtons.SetToolTip(
                buttonSave_RMV,
                "«Сохранить в файл» — сохранить обработанные данные в файл в формате CSV.");

            // Настройка таблиц
            ConfigureGrid(dataGridViewIn_RMV);
            ConfigureGrid(dataGridViewOut_RMV);

            // Настройка открытия файла
            openFileDialogTask7_RMV.Title = "Выберите CSV-файл";
            openFileDialogTask7_RMV.Filter =
                "CSV files (*.csv)|*.csv|All files (*.*)|*.*";
            openFileDialogTask7_RMV.CheckFileExists = true;
            openFileDialogTask7_RMV.Multiselect = false;

            // Настройка сохранения файла
            saveFileDialogTask7_RMV.Title = "Сохранение результата";
            saveFileDialogTask7_RMV.Filter =
                "CSV files (*.csv)|*.csv|All files (*.*)|*.*";
            saveFileDialogTask7_RMV.DefaultExt = "csv";
            saveFileDialogTask7_RMV.AddExtension = true;
            saveFileDialogTask7_RMV.FileName = "OutPutFileTask7.csv";
            saveFileDialogTask7_RMV.OverwritePrompt = true;

            // Подключение событий кнопок
            buttonOpenFile_RMV.Click += buttonOpenFile_RMV_Click;
            buttonCalculateResult_RMV.Click += buttonCalculateResult_RMV_Click;
            buttonSave_RMV.Click += buttonSave_RMV_Click;
            buttonHelp_RMV.Click += buttonHelp_RMV_Click;
        }

        // Настройка DataGridView
        private void ConfigureGrid(DataGridView grid)
        {
            grid.AllowUserToAddRows = false;
            grid.ReadOnly = true;
            grid.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;
            grid.RowHeadersVisible = false;
            grid.ColumnHeadersVisible = false;
            grid.MultiSelect = false;
            grid.SelectionMode =
                DataGridViewSelectionMode.CellSelect;
            grid.DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;
        }

        // Вывод матрицы в DataGridView
        private void FillGrid(DataGridView grid, int[,] matrix)
        {
            grid.Rows.Clear();
            grid.Columns.Clear();

            for (int j = 0; j < matrix.GetLength(1); j++)
            {
                grid.Columns.Add("Column" + j, (j + 1).ToString());
            }

            for (int i = 0; i < matrix.GetLength(0); i++)
            {
                object[] row = new object[matrix.GetLength(1)];

                for (int j = 0; j < matrix.GetLength(1); j++)
                {
                    row[j] = matrix[i, j];
                }

                grid.Rows.Add(row);
            }

            grid.ClearSelection();
            grid.CurrentCell = null;
        }

        // Открытие файла
        private void buttonOpenFile_RMV_Click(object? sender, EventArgs e)
        {
            if (openFileDialogTask7_RMV.ShowDialog(this) == DialogResult.OK)
            {
                try
                {
                    sourceMatrix = ds.ReadMatrix(openFileDialogTask7_RMV.FileName);
                    FillGrid(dataGridViewIn_RMV, sourceMatrix);

                    dataGridViewOut_RMV.Rows.Clear();
                    dataGridViewOut_RMV.Columns.Clear();

                    resultMatrix = null;
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Ошибка чтения файла: " + ex.Message,
                        "Ошибка",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
        }

        // Обработка матрицы
        private void buttonCalculateResult_RMV_Click(object? sender, EventArgs e)
        {
            if (sourceMatrix == null)
            {
                MessageBox.Show(
                    "Сначала выберите исходный файл!",
                    "Предупреждение",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            try
            {
                resultMatrix = ds.Calculate(sourceMatrix);

                FillGrid(dataGridViewOut_RMV, resultMatrix);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ошибка обработки матрицы: " + ex.Message,
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // Сохранение результата
        private void buttonSave_RMV_Click(object? sender, EventArgs e)
        {
            if (resultMatrix == null)
            {
                MessageBox.Show(
                    "Сначала выполните обработку матрицы!",
                    "Предупреждение",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (saveFileDialogTask7_RMV.ShowDialog(this) == DialogResult.OK)
            {
                try
                {
                    ds.SaveMatrix(saveFileDialogTask7_RMV.FileName, resultMatrix);

                    MessageBox.Show(
                        "Результат успешно сохранён!\n" +
                        saveFileDialogTask7_RMV.FileName,
                        "Сохранение",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Ошибка сохранения файла: " + ex.Message,
                        "Ошибка",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
        }

        // Справочная информация
        private void buttonHelp_RMV_Click(object? sender, EventArgs e)
        {
            Form helpForm = new Form();

            helpForm.Text = "Справочная информация";
            helpForm.StartPosition = FormStartPosition.CenterParent;
            helpForm.Size = new Size(720, 330);
            helpForm.FormBorderStyle = FormBorderStyle.FixedDialog;
            helpForm.MaximizeBox = false;
            helpForm.MinimizeBox = false;

            PictureBox picture = new PictureBox();

            picture.Location = new Point(15, 15);
            picture.Size = new Size(200, 260);
            picture.SizeMode = PictureBoxSizeMode.Zoom;
            picture.BorderStyle = BorderStyle.FixedSingle;

            string photoPath = Path.Combine(AppContext.BaseDirectory, "Resources", "StudentPhoto_RMV.jpg");

            if (File.Exists(photoPath))
            {
                using (Image source = Image.FromFile(photoPath))
                {
                    picture.Image = new Bitmap(source);
                }
            }
            else
            {
                MessageBox.Show(
                    "Фотография не найдена:\n" + photoPath,
                    "Предупреждение",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }

            Label info = new Label();

            info.Location = new Point(230, 20);
            info.Size = new Size(460, 260);
            info.AutoSize = false;

            info.Text =
                "Разработчик: Романов Максим Викторович, группа ИИПБ-26-1.\r\n\r\n" +
                "Программа создана в рамках изучения языка C#.\r\n\r\n" +
                "Организация: Тюменский индустриальный университет, " +
                "Высшая школа цифровых технологий (2026).\r\n\r\n" +
                "Внутреннее имя сборки: " +
                "Tyuiu.RomanovMV.Sprint6.Task7.V29.";

            info.Font = new Font("Microsoft Sans Serif", 10);

            helpForm.Controls.Add(picture);
            helpForm.Controls.Add(info);

            helpForm.ShowDialog(this);

            picture.Image?.Dispose();
            helpForm.Dispose();
        }
    }
}
