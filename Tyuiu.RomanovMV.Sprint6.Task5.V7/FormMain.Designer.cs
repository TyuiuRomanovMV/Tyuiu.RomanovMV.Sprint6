namespace Tyuiu.RomanovMV.Sprint6.Task5.V7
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea2 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend2 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series2 = new System.Windows.Forms.DataVisualization.Charting.Series();
            buttonHelp_RMV = new Button();
            groupBoxCondition_RMV = new GroupBox();
            label1 = new Label();
            buttonOpenFile_RMV = new Button();
            buttonCalculateResult_RMV = new Button();
            groupBoxOutput_RMV = new GroupBox();
            dataGridViewResult_RMV = new DataGridView();
            label4 = new Label();
            chartFunction_RMV = new System.Windows.Forms.DataVisualization.Charting.Chart();
            groupBoxCondition_RMV.SuspendLayout();
            groupBoxOutput_RMV.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewResult_RMV).BeginInit();
            ((System.ComponentModel.ISupportInitialize)chartFunction_RMV).BeginInit();
            SuspendLayout();
            // 
            // buttonHelp_RMV
            // 
            buttonHelp_RMV.BackColor = Color.FromArgb(128, 128, 255);
            buttonHelp_RMV.Location = new Point(910, 20);
            buttonHelp_RMV.Name = "buttonHelp_RMV";
            buttonHelp_RMV.Size = new Size(143, 88);
            buttonHelp_RMV.TabIndex = 13;
            buttonHelp_RMV.Text = "Справка";
            buttonHelp_RMV.UseVisualStyleBackColor = false;
            buttonHelp_RMV.Click += buttonHelp_RMV_Click;
            // 
            // groupBoxCondition_RMV
            // 
            groupBoxCondition_RMV.Controls.Add(label1);
            groupBoxCondition_RMV.Location = new Point(12, 12);
            groupBoxCondition_RMV.Name = "groupBoxCondition_RMV";
            groupBoxCondition_RMV.Size = new Size(586, 84);
            groupBoxCondition_RMV.TabIndex = 13;
            groupBoxCondition_RMV.TabStop = false;
            groupBoxCondition_RMV.Text = "Условие:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(0, 23);
            label1.Name = "label1";
            label1.Size = new Size(579, 60);
            label1.TabIndex = 0;
            label1.Text = resources.GetString("label1.Text");
            // 
            // buttonOpenFile_RMV
            // 
            buttonOpenFile_RMV.BackColor = SystemColors.Highlight;
            buttonOpenFile_RMV.Location = new Point(748, 20);
            buttonOpenFile_RMV.Name = "buttonOpenFile_RMV";
            buttonOpenFile_RMV.Size = new Size(156, 89);
            buttonOpenFile_RMV.TabIndex = 15;
            buttonOpenFile_RMV.Text = "Открыть файл";
            buttonOpenFile_RMV.UseVisualStyleBackColor = false;
            buttonOpenFile_RMV.Click += buttonOpenFile_RMV_Click;
            // 
            // buttonCalculateResult_RMV
            // 
            buttonCalculateResult_RMV.BackColor = Color.FromArgb(128, 255, 128);
            buttonCalculateResult_RMV.Location = new Point(604, 21);
            buttonCalculateResult_RMV.Name = "buttonCalculateResult_RMV";
            buttonCalculateResult_RMV.Size = new Size(138, 88);
            buttonCalculateResult_RMV.TabIndex = 14;
            buttonCalculateResult_RMV.Text = "Выполнить";
            buttonCalculateResult_RMV.UseVisualStyleBackColor = false;
            buttonCalculateResult_RMV.Click += buttonCalculateResult_RMV_Click;
            // 
            // groupBoxOutput_RMV
            // 
            groupBoxOutput_RMV.Controls.Add(dataGridViewResult_RMV);
            groupBoxOutput_RMV.Controls.Add(label4);
            groupBoxOutput_RMV.Location = new Point(12, 102);
            groupBoxOutput_RMV.Name = "groupBoxOutput_RMV";
            groupBoxOutput_RMV.Size = new Size(248, 480);
            groupBoxOutput_RMV.TabIndex = 15;
            groupBoxOutput_RMV.TabStop = false;
            groupBoxOutput_RMV.Text = "Вывод данных:";
            // 
            // dataGridViewResult_RMV
            // 
            dataGridViewResult_RMV.AllowUserToAddRows = false;
            dataGridViewResult_RMV.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewResult_RMV.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewResult_RMV.Location = new Point(6, 56);
            dataGridViewResult_RMV.MultiSelect = false;
            dataGridViewResult_RMV.Name = "dataGridViewResult_RMV";
            dataGridViewResult_RMV.ReadOnly = true;
            dataGridViewResult_RMV.RowHeadersVisible = false;
            dataGridViewResult_RMV.RowHeadersWidth = 51;
            dataGridViewResult_RMV.Size = new Size(236, 418);
            dataGridViewResult_RMV.TabIndex = 1;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(6, 33);
            label4.Name = "label4";
            label4.Size = new Size(78, 20);
            label4.TabIndex = 0;
            label4.Text = "Результат:";
            // 
            // chartFunction_RMV
            // 
            chartArea2.Name = "ChartArea1";
            chartFunction_RMV.ChartAreas.Add(chartArea2);
            legend2.Name = "Legend1";
            chartFunction_RMV.Legends.Add(legend2);
            chartFunction_RMV.Location = new Point(266, 115);
            chartFunction_RMV.Name = "chartFunction_RMV";
            series2.ChartArea = "ChartArea1";
            series2.Legend = "Legend1";
            series2.Name = "Series1";
            chartFunction_RMV.Series.Add(series2);
            chartFunction_RMV.Size = new Size(787, 467);
            chartFunction_RMV.TabIndex = 16;
            chartFunction_RMV.Text = "chart1";
            // 
            // labelTitle_RMV
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1062, 610);
            Controls.Add(buttonHelp_RMV);
            Controls.Add(buttonOpenFile_RMV);
            Controls.Add(chartFunction_RMV);
            Controls.Add(buttonCalculateResult_RMV);
            Controls.Add(groupBoxCondition_RMV);
            Controls.Add(groupBoxOutput_RMV);
            Name = "labelTitle_RMV";
            Text = "Спринт 6 | Task 5 | Вариант 7 | Романов М.В.";
            groupBoxCondition_RMV.ResumeLayout(false);
            groupBoxCondition_RMV.PerformLayout();
            groupBoxOutput_RMV.ResumeLayout(false);
            groupBoxOutput_RMV.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewResult_RMV).EndInit();
            ((System.ComponentModel.ISupportInitialize)chartFunction_RMV).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Button buttonHelp_RMV;
        private GroupBox groupBoxCondition_RMV;
        private Label label1;
        private Button buttonOpenFile_RMV;
        private Button buttonCalculateResult_RMV;
        private GroupBox groupBoxOutput_RMV;
        private Label label4;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartFunction_RMV;
        private DataGridView dataGridViewResult_RMV;
    }
}
