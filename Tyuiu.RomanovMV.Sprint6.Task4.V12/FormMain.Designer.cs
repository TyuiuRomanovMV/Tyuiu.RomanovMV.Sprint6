namespace Tyuiu.RomanovMV.Sprint6.Task4.V12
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            groupBoxCondition_RMV = new GroupBox();
            label1 = new Label();
            groupBoxInput_RMV = new GroupBox();
            buttonSave_RMV = new Button();
            textBoxStopVariable_RMV = new TextBox();
            textBoxStartVariable_RMV = new TextBox();
            buttonHelp_RMV = new Button();
            label3 = new Label();
            label2 = new Label();
            buttonCalculateResult_RMV = new Button();
            groupBoxOutput_RMV = new GroupBox();
            textBoxResult_RMV = new TextBox();
            label4 = new Label();
            chartFunction_RMV = new System.Windows.Forms.DataVisualization.Charting.Chart();
            groupBoxCondition_RMV.SuspendLayout();
            groupBoxInput_RMV.SuspendLayout();
            groupBoxOutput_RMV.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)chartFunction_RMV).BeginInit();
            SuspendLayout();
            // 
            // groupBoxCondition_RMV
            // 
            groupBoxCondition_RMV.Controls.Add(label1);
            groupBoxCondition_RMV.Location = new Point(12, 12);
            groupBoxCondition_RMV.Name = "groupBoxCondition_RMV";
            groupBoxCondition_RMV.Size = new Size(586, 84);
            groupBoxCondition_RMV.TabIndex = 10;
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
            // groupBoxInput_RMV
            // 
            groupBoxInput_RMV.Controls.Add(buttonSave_RMV);
            groupBoxInput_RMV.Controls.Add(textBoxStopVariable_RMV);
            groupBoxInput_RMV.Controls.Add(textBoxStartVariable_RMV);
            groupBoxInput_RMV.Controls.Add(buttonHelp_RMV);
            groupBoxInput_RMV.Controls.Add(label3);
            groupBoxInput_RMV.Controls.Add(label2);
            groupBoxInput_RMV.Controls.Add(buttonCalculateResult_RMV);
            groupBoxInput_RMV.Location = new Point(604, 12);
            groupBoxInput_RMV.Name = "groupBoxInput_RMV";
            groupBoxInput_RMV.Size = new Size(537, 84);
            groupBoxInput_RMV.TabIndex = 11;
            groupBoxInput_RMV.TabStop = false;
            groupBoxInput_RMV.Text = "Ввод данных:";
            // 
            // buttonSave_RMV
            // 
            buttonSave_RMV.BackColor = SystemColors.Highlight;
            buttonSave_RMV.Location = new Point(323, 9);
            buttonSave_RMV.Name = "buttonSave_RMV";
            buttonSave_RMV.Size = new Size(106, 75);
            buttonSave_RMV.TabIndex = 15;
            buttonSave_RMV.Text = "Сохранить";
            buttonSave_RMV.UseVisualStyleBackColor = false;
            buttonSave_RMV.Click += buttonSave_RMV_Click;
            // 
            // textBoxStopVariable_RMV
            // 
            textBoxStopVariable_RMV.Location = new Point(111, 46);
            textBoxStopVariable_RMV.Name = "textBoxStopVariable_RMV";
            textBoxStopVariable_RMV.Size = new Size(91, 27);
            textBoxStopVariable_RMV.TabIndex = 3;
            // 
            // textBoxStartVariable_RMV
            // 
            textBoxStartVariable_RMV.Location = new Point(6, 46);
            textBoxStartVariable_RMV.Name = "textBoxStartVariable_RMV";
            textBoxStartVariable_RMV.Size = new Size(99, 27);
            textBoxStartVariable_RMV.TabIndex = 2;
            // 
            // buttonHelp_RMV
            // 
            buttonHelp_RMV.BackColor = Color.FromArgb(128, 128, 255);
            buttonHelp_RMV.Location = new Point(435, 9);
            buttonHelp_RMV.Name = "buttonHelp_RMV";
            buttonHelp_RMV.Size = new Size(102, 75);
            buttonHelp_RMV.TabIndex = 13;
            buttonHelp_RMV.Text = "Справка";
            buttonHelp_RMV.UseVisualStyleBackColor = false;
            buttonHelp_RMV.Click += buttonHelp_RMV_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(111, 23);
            label3.Name = "label3";
            label3.Size = new Size(91, 20);
            label3.TabIndex = 1;
            label3.Text = "Конец шага";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(6, 23);
            label2.Name = "label2";
            label2.Size = new Size(99, 20);
            label2.TabIndex = 0;
            label2.Text = "Начало шага";
            // 
            // buttonCalculateResult_RMV
            // 
            buttonCalculateResult_RMV.BackColor = Color.FromArgb(128, 255, 128);
            buttonCalculateResult_RMV.Location = new Point(208, 9);
            buttonCalculateResult_RMV.Name = "buttonCalculateResult_RMV";
            buttonCalculateResult_RMV.Size = new Size(109, 75);
            buttonCalculateResult_RMV.TabIndex = 14;
            buttonCalculateResult_RMV.Text = "Выполнить";
            buttonCalculateResult_RMV.UseVisualStyleBackColor = false;
            buttonCalculateResult_RMV.Click += buttonCalculateResult_RMV_Click;
            // 
            // groupBoxOutput_RMV
            // 
            groupBoxOutput_RMV.Controls.Add(textBoxResult_RMV);
            groupBoxOutput_RMV.Controls.Add(label4);
            groupBoxOutput_RMV.Location = new Point(12, 102);
            groupBoxOutput_RMV.Name = "groupBoxOutput_RMV";
            groupBoxOutput_RMV.Size = new Size(404, 480);
            groupBoxOutput_RMV.TabIndex = 12;
            groupBoxOutput_RMV.TabStop = false;
            groupBoxOutput_RMV.Text = "Вывод данных:";
            // 
            // textBoxResult_RMV
            // 
            textBoxResult_RMV.Location = new Point(6, 56);
            textBoxResult_RMV.Multiline = true;
            textBoxResult_RMV.Name = "textBoxResult_RMV";
            textBoxResult_RMV.ScrollBars = ScrollBars.Vertical;
            textBoxResult_RMV.Size = new Size(389, 418);
            textBoxResult_RMV.TabIndex = 1;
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
            chartArea1.Name = "ChartArea1";
            chartFunction_RMV.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            chartFunction_RMV.Legends.Add(legend1);
            chartFunction_RMV.Location = new Point(431, 112);
            chartFunction_RMV.Name = "chartFunction_RMV";
            chartFunction_RMV.Palette = System.Windows.Forms.DataVisualization.Charting.ChartColorPalette.Pastel;
            series1.ChartArea = "ChartArea1";
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            chartFunction_RMV.Series.Add(series1);
            chartFunction_RMV.Size = new Size(710, 470);
            chartFunction_RMV.TabIndex = 13;
            chartFunction_RMV.Text = "chart1";
            chartFunction_RMV.Click += chartFunction_RMV_Click;
            // 
            // labelTitle_RMV
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1149, 594);
            Controls.Add(chartFunction_RMV);
            Controls.Add(groupBoxCondition_RMV);
            Controls.Add(groupBoxInput_RMV);
            Controls.Add(groupBoxOutput_RMV);
            Name = "labelTitle_RMV";
            Text = "Спринт 6 | Task 4 | Вариант 12 | Романов М.В.";
            groupBoxCondition_RMV.ResumeLayout(false);
            groupBoxCondition_RMV.PerformLayout();
            groupBoxInput_RMV.ResumeLayout(false);
            groupBoxInput_RMV.PerformLayout();
            groupBoxOutput_RMV.ResumeLayout(false);
            groupBoxOutput_RMV.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)chartFunction_RMV).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBoxCondition_RMV;
        private Label label1;
        private GroupBox groupBoxInput_RMV;
        private TextBox textBoxStopVariable_RMV;
        private TextBox textBoxStartVariable_RMV;
        private Label label3;
        private Label label2;
        private GroupBox groupBoxOutput_RMV;
        private Label label4;
        private Button buttonCalculateResult_RMV;
        private Button buttonHelp_RMV;
        private Button buttonSave_RMV;
        private TextBox textBoxResult_RMV;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartFunction_RMV;
    }
}
