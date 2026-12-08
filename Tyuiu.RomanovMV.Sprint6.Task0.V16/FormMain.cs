

using Tyuiu.RomanovMV.Sprint6.Task0.V16.Lib;

namespace Tyuiu.RomanovMV.Sprint6.Task0.V16
{
    public partial class FormMain_RMV : Form
    {

        public FormMain_RMV()
        {
            InitializeComponent();
        }


        private void textBoxVarA_KeyPass(object sender, KeyEventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void FormMain_Load(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                int x = Convert.ToInt32(textBoxInputX_RMV.Text);

                if (x == 0)
                {
                    MessageBox.Show("X не может быть равен нулю!");
                    return;
                }

                DataService ds = new DataService();

                double result = ds.Calculate(x);

                textBoxResult_RMV.Text = result.ToString("F3");
            }
            catch
            {
                MessageBox.Show("Введены неверные данные", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void labelTitle_RMV_Click(object sender, EventArgs e)
        {

        }

        private void labelInputX_RMV_Click(object sender, EventArgs e)
        {

        }

        private void buttonHelp_RMV_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 0 выполнил студент группы ИИПБ-26-1 Романов Максим Викторович", "Справочная информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void textBoxResult_RMV_Click(object sender, EventArgs e)
        {

        }
    }
}
