namespace Tyuiu.RomanovMV.Sprint6.Task3.V16
{
    partial class labelTitle_RMV
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(labelTitle_RMV));
            groupBoxCondition_RMV = new GroupBox();
            labelCondition_RMV = new Label();
            buttonCalculateResult_RMV = new Button();
            groupBoxOutput_RMV = new GroupBox();
            textBoxResult_RMV = new TextBox();
            labelResult_RMV = new Label();
            buttonHelp_RMV = new Button();
            dataGridViewMatrix_RMV = new DataGridView();
            groupBoxCondition_RMV.SuspendLayout();
            groupBoxOutput_RMV.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewMatrix_RMV).BeginInit();
            SuspendLayout();
            // 
            // groupBoxCondition_RMV
            // 
            groupBoxCondition_RMV.Controls.Add(labelCondition_RMV);
            groupBoxCondition_RMV.Location = new Point(12, 12);
            groupBoxCondition_RMV.Name = "groupBoxCondition_RMV";
            groupBoxCondition_RMV.Size = new Size(259, 255);
            groupBoxCondition_RMV.TabIndex = 10;
            groupBoxCondition_RMV.TabStop = false;
            groupBoxCondition_RMV.Text = "Условие:";
            // 
            // labelCondition_RMV
            // 
            labelCondition_RMV.AutoSize = true;
            labelCondition_RMV.Location = new Point(0, 23);
            labelCondition_RMV.Name = "labelCondition_RMV";
            labelCondition_RMV.Size = new Size(193, 160);
            labelCondition_RMV.TabIndex = 0;
            labelCondition_RMV.Text = resources.GetString("labelCondition_RMV.Text");
            // 
            // buttonCalculateResult_RMV
            // 
            buttonCalculateResult_RMV.BackColor = Color.FromArgb(128, 255, 128);
            buttonCalculateResult_RMV.Location = new Point(121, 273);
            buttonCalculateResult_RMV.Name = "buttonCalculateResult_RMV";
            buttonCalculateResult_RMV.Size = new Size(150, 47);
            buttonCalculateResult_RMV.TabIndex = 14;
            buttonCalculateResult_RMV.Text = "Выполнить";
            buttonCalculateResult_RMV.UseVisualStyleBackColor = false;
            buttonCalculateResult_RMV.Click += buttonCalculateResult_RMV_Click;
            // 
            // groupBoxOutput_RMV
            // 
            groupBoxOutput_RMV.Controls.Add(textBoxResult_RMV);
            groupBoxOutput_RMV.Controls.Add(labelResult_RMV);
            groupBoxOutput_RMV.Location = new Point(644, 12);
            groupBoxOutput_RMV.Name = "groupBoxOutput_RMV";
            groupBoxOutput_RMV.Size = new Size(348, 316);
            groupBoxOutput_RMV.TabIndex = 12;
            groupBoxOutput_RMV.TabStop = false;
            groupBoxOutput_RMV.Text = "Вывод данных:";
            // 
            // textBoxResult_RMV
            // 
            textBoxResult_RMV.BackColor = Color.RosyBrown;
            textBoxResult_RMV.Location = new Point(6, 56);
            textBoxResult_RMV.Multiline = true;
            textBoxResult_RMV.Name = "textBoxResult_RMV";
            textBoxResult_RMV.Size = new Size(331, 254);
            textBoxResult_RMV.TabIndex = 1;
            // 
            // labelResult_RMV
            // 
            labelResult_RMV.AutoSize = true;
            labelResult_RMV.Location = new Point(6, 33);
            labelResult_RMV.Name = "labelResult_RMV";
            labelResult_RMV.Size = new Size(78, 20);
            labelResult_RMV.TabIndex = 0;
            labelResult_RMV.Text = "Результат:";
            // 
            // buttonHelp_RMV
            // 
            buttonHelp_RMV.BackColor = Color.FromArgb(128, 128, 255);
            buttonHelp_RMV.Location = new Point(12, 273);
            buttonHelp_RMV.Name = "buttonHelp_RMV";
            buttonHelp_RMV.Size = new Size(103, 47);
            buttonHelp_RMV.TabIndex = 13;
            buttonHelp_RMV.Text = "?";
            buttonHelp_RMV.UseVisualStyleBackColor = false;
            buttonHelp_RMV.Click += buttonHelp_RMV_Click;
            // 
            // dataGridViewMatrix_RMV
            // 
            dataGridViewMatrix_RMV.BackgroundColor = Color.Silver;
            dataGridViewMatrix_RMV.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewMatrix_RMV.Location = new Point(277, 23);
            dataGridViewMatrix_RMV.Name = "dataGridViewMatrix_RMV";
            dataGridViewMatrix_RMV.RowHeadersWidth = 51;
            dataGridViewMatrix_RMV.Size = new Size(361, 305);
            dataGridViewMatrix_RMV.TabIndex = 15;
            dataGridViewMatrix_RMV.CellContentClick += dataGridViewMatrix_RMV_CellContentClick;
            // 
            // labelTitle_RMV
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(993, 332);
            Controls.Add(dataGridViewMatrix_RMV);
            Controls.Add(groupBoxCondition_RMV);
            Controls.Add(buttonCalculateResult_RMV);
            Controls.Add(groupBoxOutput_RMV);
            Controls.Add(buttonHelp_RMV);
            Name = "labelTitle_RMV";
            Text = "Спринт 6 | Таск 3 | Вариант 16 | Романов М.В.";
            groupBoxCondition_RMV.ResumeLayout(false);
            groupBoxCondition_RMV.PerformLayout();
            groupBoxOutput_RMV.ResumeLayout(false);
            groupBoxOutput_RMV.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewMatrix_RMV).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBoxCondition_RMV;
        private Label labelCondition_RMV;
        private Button buttonCalculateResult_RMV;
        private GroupBox groupBoxOutput_RMV;
        private Label labelResult_RMV;
        private Button buttonHelp_RMV;
        private DataGridView dataGridViewMatrix_RMV;
        private TextBox textBoxResult_RMV;
    }
}
