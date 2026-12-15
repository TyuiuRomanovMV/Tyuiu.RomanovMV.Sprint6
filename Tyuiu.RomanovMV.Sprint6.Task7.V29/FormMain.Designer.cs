namespace Tyuiu.RomanovMV.Sprint6.Task7.V29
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
            buttonHelp_RMV = new Button();
            groupBoxOutput_RMV = new GroupBox();
            dataGridViewOut_RMV = new DataGridView();
            buttonCalculateResult_RMV = new Button();
            groupBoxInput_RMV = new GroupBox();
            dataGridViewIn_RMV = new DataGridView();
            openFileDialogTask7_RMV = new OpenFileDialog();
            buttonOpenFile_RMV = new Button();
            groupBoxCondition_RMV = new GroupBox();
            labelCondition_RMV = new Label();
            buttonSave_RMV = new Button();
            saveFileDialogTask7_RMV = new SaveFileDialog();
            groupBoxOutput_RMV.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewOut_RMV).BeginInit();
            groupBoxInput_RMV.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewIn_RMV).BeginInit();
            groupBoxCondition_RMV.SuspendLayout();
            SuspendLayout();
            // 
            // buttonHelp_RMV
            // 
            buttonHelp_RMV.BackColor = Color.FromArgb(128, 128, 255);
            buttonHelp_RMV.BackgroundImage = (Image)resources.GetObject("buttonHelp_RMV.BackgroundImage");
            buttonHelp_RMV.BackgroundImageLayout = ImageLayout.Zoom;
            buttonHelp_RMV.Location = new Point(772, 20);
            buttonHelp_RMV.Name = "buttonHelp_RMV";
            buttonHelp_RMV.Size = new Size(82, 75);
            buttonHelp_RMV.TabIndex = 22;
            buttonHelp_RMV.UseVisualStyleBackColor = false;
            buttonHelp_RMV.Click += buttonHelp_RMV_Click;
            // 
            // groupBoxOutput_RMV
            // 
            groupBoxOutput_RMV.Controls.Add(dataGridViewOut_RMV);
            groupBoxOutput_RMV.Location = new Point(439, 184);
            groupBoxOutput_RMV.Name = "groupBoxOutput_RMV";
            groupBoxOutput_RMV.Size = new Size(415, 404);
            groupBoxOutput_RMV.TabIndex = 26;
            groupBoxOutput_RMV.TabStop = false;
            groupBoxOutput_RMV.Text = "Вывод данных:";
            // 
            // dataGridViewOut_RMV
            // 
            dataGridViewOut_RMV.AllowUserToAddRows = false;
            dataGridViewOut_RMV.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewOut_RMV.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewOut_RMV.ColumnHeadersVisible = false;
            dataGridViewOut_RMV.Location = new Point(6, 26);
            dataGridViewOut_RMV.MultiSelect = false;
            dataGridViewOut_RMV.Name = "dataGridViewOut_RMV";
            dataGridViewOut_RMV.ReadOnly = true;
            dataGridViewOut_RMV.RowHeadersVisible = false;
            dataGridViewOut_RMV.RowHeadersWidth = 51;
            dataGridViewOut_RMV.SelectionMode = DataGridViewSelectionMode.CellSelect;
            dataGridViewOut_RMV.Size = new Size(403, 372);
            dataGridViewOut_RMV.TabIndex = 0;
            // 
            // buttonCalculateResult_RMV
            // 
            buttonCalculateResult_RMV.BackColor = Color.FromArgb(128, 255, 128);
            buttonCalculateResult_RMV.BackgroundImage = (Image)resources.GetObject("buttonCalculateResult_RMV.BackgroundImage");
            buttonCalculateResult_RMV.BackgroundImageLayout = ImageLayout.Zoom;
            buttonCalculateResult_RMV.Location = new Point(97, 12);
            buttonCalculateResult_RMV.Name = "buttonCalculateResult_RMV";
            buttonCalculateResult_RMV.Size = new Size(77, 76);
            buttonCalculateResult_RMV.TabIndex = 24;
            buttonCalculateResult_RMV.UseVisualStyleBackColor = false;
            // 
            // groupBoxInput_RMV
            // 
            groupBoxInput_RMV.Controls.Add(dataGridViewIn_RMV);
            groupBoxInput_RMV.Location = new Point(12, 184);
            groupBoxInput_RMV.Name = "groupBoxInput_RMV";
            groupBoxInput_RMV.Size = new Size(421, 404);
            groupBoxInput_RMV.TabIndex = 27;
            groupBoxInput_RMV.TabStop = false;
            groupBoxInput_RMV.Text = "Ввод данных:";
            // 
            // dataGridViewIn_RMV
            // 
            dataGridViewIn_RMV.AllowUserToAddRows = false;
            dataGridViewIn_RMV.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewIn_RMV.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewIn_RMV.ColumnHeadersVisible = false;
            dataGridViewIn_RMV.Location = new Point(6, 26);
            dataGridViewIn_RMV.MultiSelect = false;
            dataGridViewIn_RMV.Name = "dataGridViewIn_RMV";
            dataGridViewIn_RMV.ReadOnly = true;
            dataGridViewIn_RMV.RowHeadersVisible = false;
            dataGridViewIn_RMV.RowHeadersWidth = 51;
            dataGridViewIn_RMV.SelectionMode = DataGridViewSelectionMode.CellSelect;
            dataGridViewIn_RMV.Size = new Size(409, 372);
            dataGridViewIn_RMV.TabIndex = 0;
            // 
            // openFileDialogTask7_RMV
            // 
            openFileDialogTask7_RMV.FileName = "openFileDialog1";
            openFileDialogTask7_RMV.Filter = "CSV files (*.csv)\\|*.csv\\|All files (*.*)\\|*.*";
            openFileDialogTask7_RMV.Title = "Выберите исходную матрицу";
            // 
            // buttonOpenFile_RMV
            // 
            buttonOpenFile_RMV.BackColor = SystemColors.Highlight;
            buttonOpenFile_RMV.BackgroundImage = (Image)resources.GetObject("buttonOpenFile_RMV.BackgroundImage");
            buttonOpenFile_RMV.BackgroundImageLayout = ImageLayout.Zoom;
            buttonOpenFile_RMV.Location = new Point(12, 12);
            buttonOpenFile_RMV.Name = "buttonOpenFile_RMV";
            buttonOpenFile_RMV.Size = new Size(79, 76);
            buttonOpenFile_RMV.TabIndex = 25;
            buttonOpenFile_RMV.UseVisualStyleBackColor = false;
            // 
            // groupBoxCondition_RMV
            // 
            groupBoxCondition_RMV.Controls.Add(labelCondition_RMV);
            groupBoxCondition_RMV.Location = new Point(12, 94);
            groupBoxCondition_RMV.Name = "groupBoxCondition_RMV";
            groupBoxCondition_RMV.Size = new Size(842, 84);
            groupBoxCondition_RMV.TabIndex = 28;
            groupBoxCondition_RMV.TabStop = false;
            groupBoxCondition_RMV.Text = "Условие:";
            // 
            // labelCondition_RMV
            // 
            labelCondition_RMV.AutoSize = true;
            labelCondition_RMV.Location = new Point(0, 23);
            labelCondition_RMV.Name = "labelCondition_RMV";
            labelCondition_RMV.Size = new Size(832, 60);
            labelCondition_RMV.TabIndex = 0;
            labelCondition_RMV.Text = resources.GetString("labelCondition_RMV.Text");
            // 
            // buttonSave_RMV
            // 
            buttonSave_RMV.BackgroundImage = Properties.Resources.save_icon_rmv;
            buttonSave_RMV.BackgroundImageLayout = ImageLayout.Zoom;
            buttonSave_RMV.Location = new Point(180, 12);
            buttonSave_RMV.Name = "buttonSave_RMV";
            buttonSave_RMV.Size = new Size(79, 76);
            buttonSave_RMV.TabIndex = 29;
            buttonSave_RMV.UseVisualStyleBackColor = true;
            // 
            // saveFileDialogTask7_RMV
            // 
            saveFileDialogTask7_RMV.DefaultExt = "csv";
            saveFileDialogTask7_RMV.FileName = "OutPutFileTask7.csv";
            saveFileDialogTask7_RMV.Filter = "CSV files (*.csv)\\|*.csv\\|All files (*.*)\\|*.*";
            saveFileDialogTask7_RMV.Title = "Сохранение результата";
            // 
            // labelTitle_RMV
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(866, 596);
            Controls.Add(buttonSave_RMV);
            Controls.Add(groupBoxCondition_RMV);
            Controls.Add(buttonHelp_RMV);
            Controls.Add(groupBoxOutput_RMV);
            Controls.Add(buttonCalculateResult_RMV);
            Controls.Add(groupBoxInput_RMV);
            Controls.Add(buttonOpenFile_RMV);
            Name = "labelTitle_RMV";
            Text = "Спринт 6 | Task 7 | Вариант 29 | Романов М.В.";
            groupBoxOutput_RMV.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewOut_RMV).EndInit();
            groupBoxInput_RMV.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewIn_RMV).EndInit();
            groupBoxCondition_RMV.ResumeLayout(false);
            groupBoxCondition_RMV.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Button buttonHelp_RMV;
        private GroupBox groupBoxOutput_RMV;
        private Button buttonCalculateResult_RMV;
        private GroupBox groupBoxInput_RMV;
        private OpenFileDialog openFileDialogTask7_RMV;
        private Button buttonOpenFile_RMV;
        private DataGridView dataGridViewOut_RMV;
        private DataGridView dataGridViewIn_RMV;
        private GroupBox groupBoxCondition_RMV;
        private Label labelCondition_RMV;
        private Button buttonSave_RMV;
        private SaveFileDialog saveFileDialogTask7_RMV;
    }
}
