namespace Tyuiu.RomanovMV.Sprint6.Task2.V18
{
    partial class FormMain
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormMain));
            groupBoxCondition_RMV = new GroupBox();
            label1 = new Label();
            groupBoxInput_RMV = new GroupBox();
            textBoxStopVariable_RMV = new TextBox();
            textBoxStartVariable_RMV = new TextBox();
            label3 = new Label();
            label2 = new Label();
            groupBoxOutput_RMV = new GroupBox();
            dataGridViewResult_RMV = new DataGridView();
            ColumnX_RMV = new DataGridViewTextBoxColumn();
            ColumnFx_RMV = new DataGridViewTextBoxColumn();
            label4 = new Label();
            buttonCalculateResult_RMV = new Button();
            buttonHelp_RMV = new Button();
            groupBoxCondition_RMV.SuspendLayout();
            groupBoxInput_RMV.SuspendLayout();
            groupBoxOutput_RMV.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewResult_RMV).BeginInit();
            SuspendLayout();
            // 
            // groupBoxCondition_RMV
            // 
            groupBoxCondition_RMV.Controls.Add(label1);
            groupBoxCondition_RMV.Location = new Point(1, 25);
            groupBoxCondition_RMV.Name = "groupBoxCondition_RMV";
            groupBoxCondition_RMV.Size = new Size(502, 310);
            groupBoxCondition_RMV.TabIndex = 5;
            groupBoxCondition_RMV.TabStop = false;
            groupBoxCondition_RMV.Text = "Условие:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(0, 23);
            label1.Name = "label1";
            label1.Size = new Size(346, 140);
            label1.TabIndex = 0;
            label1.Text = resources.GetString("label1.Text");
            // 
            // groupBoxInput_RMV
            // 
            groupBoxInput_RMV.Controls.Add(textBoxStopVariable_RMV);
            groupBoxInput_RMV.Controls.Add(textBoxStartVariable_RMV);
            groupBoxInput_RMV.Controls.Add(label3);
            groupBoxInput_RMV.Controls.Add(label2);
            groupBoxInput_RMV.Location = new Point(1, 341);
            groupBoxInput_RMV.Name = "groupBoxInput_RMV";
            groupBoxInput_RMV.Size = new Size(219, 84);
            groupBoxInput_RMV.TabIndex = 6;
            groupBoxInput_RMV.TabStop = false;
            groupBoxInput_RMV.Text = "Ввод данных:";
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
            // groupBoxOutput_RMV
            // 
            groupBoxOutput_RMV.Controls.Add(dataGridViewResult_RMV);
            groupBoxOutput_RMV.Controls.Add(label4);
            groupBoxOutput_RMV.Location = new Point(509, 25);
            groupBoxOutput_RMV.Name = "groupBoxOutput_RMV";
            groupBoxOutput_RMV.Size = new Size(489, 400);
            groupBoxOutput_RMV.TabIndex = 7;
            groupBoxOutput_RMV.TabStop = false;
            groupBoxOutput_RMV.Text = "Вывод данных:";
            // 
            // dataGridViewResult_RMV
            // 
            dataGridViewResult_RMV.AllowUserToAddRows = false;
            dataGridViewResult_RMV.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewResult_RMV.BackgroundColor = Color.RosyBrown;
            dataGridViewResult_RMV.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewResult_RMV.Columns.AddRange(new DataGridViewColumn[] { ColumnX_RMV, ColumnFx_RMV });
            dataGridViewResult_RMV.Location = new Point(6, 56);
            dataGridViewResult_RMV.MultiSelect = false;
            dataGridViewResult_RMV.Name = "dataGridViewResult_RMV";
            dataGridViewResult_RMV.ReadOnly = true;
            dataGridViewResult_RMV.RowHeadersVisible = false;
            dataGridViewResult_RMV.RowHeadersWidth = 51;
            dataGridViewResult_RMV.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewResult_RMV.Size = new Size(477, 338);
            dataGridViewResult_RMV.TabIndex = 1;
            // 
            // ColumnX_RMV
            // 
            ColumnX_RMV.HeaderText = "X";
            ColumnX_RMV.MinimumWidth = 6;
            ColumnX_RMV.Name = "ColumnX_RMV";
            ColumnX_RMV.ReadOnly = true;
            // 
            // ColumnFx_RMV
            // 
            ColumnFx_RMV.HeaderText = "F(X)";
            ColumnFx_RMV.MinimumWidth = 6;
            ColumnFx_RMV.Name = "ColumnFx_RMV";
            ColumnFx_RMV.ReadOnly = true;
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
            // buttonCalculateResult_RMV
            // 
            buttonCalculateResult_RMV.BackColor = Color.FromArgb(128, 255, 128);
            buttonCalculateResult_RMV.Location = new Point(353, 350);
            buttonCalculateResult_RMV.Name = "buttonCalculateResult_RMV";
            buttonCalculateResult_RMV.Size = new Size(150, 75);
            buttonCalculateResult_RMV.TabIndex = 9;
            buttonCalculateResult_RMV.Text = "Выполнить";
            buttonCalculateResult_RMV.UseVisualStyleBackColor = false;
            buttonCalculateResult_RMV.Click += buttonCalculateResult_RMV_Click;
            // 
            // buttonHelp_RMV
            // 
            buttonHelp_RMV.BackColor = Color.FromArgb(128, 128, 255);
            buttonHelp_RMV.Location = new Point(226, 350);
            buttonHelp_RMV.Name = "buttonHelp_RMV";
            buttonHelp_RMV.Size = new Size(121, 75);
            buttonHelp_RMV.TabIndex = 8;
            buttonHelp_RMV.Text = "Справка";
            buttonHelp_RMV.UseVisualStyleBackColor = false;
            buttonHelp_RMV.Click += buttonHelp_RMV_Click;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1022, 450);
            Controls.Add(groupBoxCondition_RMV);
            Controls.Add(groupBoxInput_RMV);
            Controls.Add(groupBoxOutput_RMV);
            Controls.Add(buttonCalculateResult_RMV);
            Controls.Add(buttonHelp_RMV);
            Name = "FormMain";
            Text = "Спринт 6 | Таск 2 | Вариант 18 | Романов М.В.";
            groupBoxCondition_RMV.ResumeLayout(false);
            groupBoxCondition_RMV.PerformLayout();
            groupBoxInput_RMV.ResumeLayout(false);
            groupBoxInput_RMV.PerformLayout();
            groupBoxOutput_RMV.ResumeLayout(false);
            groupBoxOutput_RMV.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewResult_RMV).EndInit();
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
        private DataGridView dataGridViewResult_RMV;
        private DataGridViewTextBoxColumn ColumnX_RMV;
        private DataGridViewTextBoxColumn ColumnFx_RMV;
    }
}
