namespace Tyuiu.RomanovMV.Sprint6.Task6.V9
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
            buttonHelp_RMV = new Button();
            groupBoxCondition_RMV = new GroupBox();
            labelCondition_RMV = new Label();
            buttonCalculateResult_RMV = new Button();
            groupBoxOutput_RMV = new GroupBox();
            textBoxOut_RMV = new TextBox();
            groupBoxInput_RMV = new GroupBox();
            textBoxIn_RMV = new TextBox();
            openFileDialogTask6_RMV = new OpenFileDialog();
            buttonOpenFile_RMV = new Button();
            groupBoxCondition_RMV.SuspendLayout();
            groupBoxOutput_RMV.SuspendLayout();
            groupBoxInput_RMV.SuspendLayout();
            SuspendLayout();
            // 
            // buttonHelp_RMV
            // 
            buttonHelp_RMV.BackColor = Color.FromArgb(128, 128, 255);
            buttonHelp_RMV.BackgroundImage = (Image)resources.GetObject("buttonHelp_RMV.BackgroundImage");
            buttonHelp_RMV.BackgroundImageLayout = ImageLayout.Zoom;
            buttonHelp_RMV.Location = new Point(771, 13);
            buttonHelp_RMV.Name = "buttonHelp_RMV";
            buttonHelp_RMV.Size = new Size(82, 75);
            buttonHelp_RMV.TabIndex = 16;
            buttonHelp_RMV.UseVisualStyleBackColor = false;
            // 
            // groupBoxCondition_RMV
            // 
            groupBoxCondition_RMV.Controls.Add(labelCondition_RMV);
            groupBoxCondition_RMV.Location = new Point(11, 5);
            groupBoxCondition_RMV.Name = "groupBoxCondition_RMV";
            groupBoxCondition_RMV.Size = new Size(586, 84);
            groupBoxCondition_RMV.TabIndex = 17;
            groupBoxCondition_RMV.TabStop = false;
            groupBoxCondition_RMV.Text = "Условие:";
            // 
            // labelCondition_RMV
            // 
            labelCondition_RMV.AutoSize = true;
            labelCondition_RMV.Location = new Point(0, 23);
            labelCondition_RMV.Name = "labelCondition_RMV";
            labelCondition_RMV.Size = new Size(575, 60);
            labelCondition_RMV.TabIndex = 0;
            labelCondition_RMV.Text = resources.GetString("labelCondition_RMV.Text");
            // 
            // buttonCalculateResult_RMV
            // 
            buttonCalculateResult_RMV.BackColor = Color.FromArgb(128, 255, 128);
            buttonCalculateResult_RMV.BackgroundImage = (Image)resources.GetObject("buttonCalculateResult_RMV.BackgroundImage");
            buttonCalculateResult_RMV.BackgroundImageLayout = ImageLayout.Zoom;
            buttonCalculateResult_RMV.Location = new Point(688, 13);
            buttonCalculateResult_RMV.Name = "buttonCalculateResult_RMV";
            buttonCalculateResult_RMV.Size = new Size(77, 76);
            buttonCalculateResult_RMV.TabIndex = 18;
            buttonCalculateResult_RMV.UseVisualStyleBackColor = false;
            // 
            // groupBoxOutput_RMV
            // 
            groupBoxOutput_RMV.Controls.Add(textBoxOut_RMV);
            groupBoxOutput_RMV.Location = new Point(438, 95);
            groupBoxOutput_RMV.Name = "groupBoxOutput_RMV";
            groupBoxOutput_RMV.Size = new Size(415, 404);
            groupBoxOutput_RMV.TabIndex = 20;
            groupBoxOutput_RMV.TabStop = false;
            groupBoxOutput_RMV.Text = "Вывод данных:";
            // 
            // textBoxOut_RMV
            // 
            textBoxOut_RMV.BackColor = SystemColors.ControlDark;
            textBoxOut_RMV.Location = new Point(6, 26);
            textBoxOut_RMV.Multiline = true;
            textBoxOut_RMV.Name = "textBoxOut_RMV";
            textBoxOut_RMV.ReadOnly = true;
            textBoxOut_RMV.ScrollBars = ScrollBars.Vertical;
            textBoxOut_RMV.Size = new Size(403, 369);
            textBoxOut_RMV.TabIndex = 1;
            textBoxOut_RMV.TextChanged += textBox2_TextChanged;
            // 
            // groupBoxInput_RMV
            // 
            groupBoxInput_RMV.Controls.Add(textBoxIn_RMV);
            groupBoxInput_RMV.Location = new Point(11, 95);
            groupBoxInput_RMV.Name = "groupBoxInput_RMV";
            groupBoxInput_RMV.Size = new Size(421, 404);
            groupBoxInput_RMV.TabIndex = 21;
            groupBoxInput_RMV.TabStop = false;
            groupBoxInput_RMV.Text = "Ввод данных:";
            // 
            // textBoxIn_RMV
            // 
            textBoxIn_RMV.BackColor = SystemColors.ControlDark;
            textBoxIn_RMV.Location = new Point(6, 26);
            textBoxIn_RMV.Multiline = true;
            textBoxIn_RMV.Name = "textBoxIn_RMV";
            textBoxIn_RMV.ReadOnly = true;
            textBoxIn_RMV.ScrollBars = ScrollBars.Vertical;
            textBoxIn_RMV.Size = new Size(409, 369);
            textBoxIn_RMV.TabIndex = 0;
            // 
            // openFileDialogTask6_RMV
            // 
            openFileDialogTask6_RMV.FileName = "openFileDialog1";
            // 
            // buttonOpenFile_RMV
            // 
            buttonOpenFile_RMV.BackColor = SystemColors.Highlight;
            buttonOpenFile_RMV.BackgroundImage = (Image)resources.GetObject("buttonOpenFile_RMV.BackgroundImage");
            buttonOpenFile_RMV.BackgroundImageLayout = ImageLayout.Zoom;
            buttonOpenFile_RMV.Location = new Point(603, 12);
            buttonOpenFile_RMV.Name = "buttonOpenFile_RMV";
            buttonOpenFile_RMV.Size = new Size(79, 76);
            buttonOpenFile_RMV.TabIndex = 19;
            buttonOpenFile_RMV.UseVisualStyleBackColor = false;
            buttonOpenFile_RMV.Click += textBox2_TextChanged;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(863, 499);
            Controls.Add(groupBoxInput_RMV);
            Controls.Add(buttonHelp_RMV);
            Controls.Add(groupBoxCondition_RMV);
            Controls.Add(buttonOpenFile_RMV);
            Controls.Add(buttonCalculateResult_RMV);
            Controls.Add(groupBoxOutput_RMV);
            Name = "FormMain";
            Text = "Спринт 6 | Task 6 | Вариант 9 | Романов М.В.";
            groupBoxCondition_RMV.ResumeLayout(false);
            groupBoxCondition_RMV.PerformLayout();
            groupBoxOutput_RMV.ResumeLayout(false);
            groupBoxOutput_RMV.PerformLayout();
            groupBoxInput_RMV.ResumeLayout(false);
            groupBoxInput_RMV.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Button buttonHelp_RMV;
        private GroupBox groupBoxCondition_RMV;
        private Label labelCondition_RMV;
        private Button buttonCalculateResult_RMV;
        private GroupBox groupBoxOutput_RMV;
        private TextBox textBoxOut_RMV;
        private GroupBox groupBoxInput_RMV;
        private TextBox textBoxIn_RMV;
        private OpenFileDialog openFileDialogTask6_RMV;
        private Button buttonOpenFile_RMV;
    }
}
