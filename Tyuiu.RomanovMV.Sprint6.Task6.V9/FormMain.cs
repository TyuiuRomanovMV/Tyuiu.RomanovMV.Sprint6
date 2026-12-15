using System;
using System.IO;
using System.Text;
using System.Drawing;
using System.Windows.Forms;
using Tyuiu.RomanovMV.Sprint6.Task6.V9.Lib;

namespace Tyuiu.RomanovMV.Sprint6.Task6.V9
{
    public partial class FormMain : Form
    {
        private string selectedFilePath = "";

        public FormMain()
        {
            InitializeComponent();

            textBoxIn_RMV.Multiline = true;
            textBoxIn_RMV.ReadOnly = true;
            textBoxIn_RMV.ScrollBars = ScrollBars.Vertical;
            textBoxIn_RMV.WordWrap = true;
            textBoxIn_RMV.Font = new Font("Consolas", 11);

            textBoxOut_RMV.Multiline = true;
            textBoxOut_RMV.ReadOnly = true;
            textBoxOut_RMV.ScrollBars = ScrollBars.Vertical;
            textBoxOut_RMV.WordWrap = true;
            textBoxOut_RMV.Font = new Font("Consolas", 11);

            openFileDialogTask6_RMV.Title = "Выберите текстовый файл";
            openFileDialogTask6_RMV.Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*";
            openFileDialogTask6_RMV.CheckFileExists = true;
            openFileDialogTask6_RMV.Multiselect = false;

            buttonOpenFile_RMV.Click += buttonOpenFile_RMV_Click;
            buttonCalculateResult_RMV.Click += buttonCalculateResult_RMV_Click;
            buttonHelp_RMV.Click += buttonHelp_RMV_Click;
        }

        private void buttonOpenFile_RMV_Click(object sender, EventArgs e)
        {
            if (openFileDialogTask6_RMV.ShowDialog(this) == DialogResult.OK)
            {
                try
                {
                    selectedFilePath = openFileDialogTask6_RMV.FileName;

                    textBoxIn_RMV.Text = File.ReadAllText(selectedFilePath, Encoding.UTF8);

                    textBoxOut_RMV.Clear();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка открытия файла: " + ex.Message,
                        "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void buttonCalculateResult_RMV_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(selectedFilePath))
            {
                MessageBox.Show("Сначала выберите файл!",
                    "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                DataService ds = new DataService();

                string result = ds.CollectTextFromFile(selectedFilePath);

                textBoxOut_RMV.Text = result;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка обработки файла: " + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonHelp_RMV_Click(object sender, EventArgs e)
        {
            Form helpForm = new Form();

            helpForm.Text = "Справочная информация";
            helpForm.StartPosition = FormStartPosition.CenterParent;
            helpForm.Size = new Size(650, 330);
            helpForm.FormBorderStyle = FormBorderStyle.FixedDialog;
            helpForm.MaximizeBox = false;
            helpForm.MinimizeBox = false;

            PictureBox picture = new PictureBox();

            picture.Location = new Point(15, 15);
            picture.Size = new Size(200, 250);
            picture.SizeMode = PictureBoxSizeMode.Zoom;
            picture.BorderStyle = BorderStyle.FixedSingle;

            string photoPath = Path.Combine(
                AppContext.BaseDirectory,
                "Resources",
                "StudentPhoto_RMV.jpg"
            );

            if (File.Exists(photoPath))
            {
                using (Image source = Image.FromFile(photoPath))
                {
                    picture.Image = new Bitmap(source);
                }
            }

            Label info = new Label();

            info.Location = new Point(230, 20);
            info.Size = new Size(385, 240);
            info.Text =
                "Разработчик: Романов Максим Викторович, группа ИИПБ-26-1.\r\n\r\n" +
                "Программа создана в рамках изучения языка C#.\r\n\r\n" +
                "Организация: Тюменский индустриальный университет, " +
                "Высшая школа цифровых технологий (2023).\r\n\r\n" +
                "Внутреннее имя сборки: " +
                "Tyuiu.RomanovMV.Sprint6.Task6.V9.";
            info.Font = new Font("Microsoft Sans Serif", 10);

            helpForm.Controls.Add(picture);
            helpForm.Controls.Add(info);

            helpForm.ShowDialog(this);

            picture.Image?.Dispose();
            helpForm.Dispose();


            
        }
        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }
    }
}