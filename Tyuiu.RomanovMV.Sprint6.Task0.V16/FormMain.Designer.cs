namespace Tyuiu.RomanovMV.Sprint6.Task0.V16
{
    partial class FormMain_RMV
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormMain_RMV));
            labelExpression_RMV = new Label();
            labelResult_RMV = new Label();
            buttonCalculate_RMV_Click = new Button();
            textBoxInputX_RMV = new TextBox();
            textBoxResult_RMV = new Label();
            labelTitle_RMV = new Label();
            labelInputX_RMV = new Label();
            groupBoxCondition_RMV = new GroupBox();
            groupBoxInputData_RMV = new GroupBox();
            groupBoxOutputData_RMV = new GroupBox();
            buttonHelp_RMV = new Button();
            groupBoxCondition_RMV.SuspendLayout();
            groupBoxInputData_RMV.SuspendLayout();
            groupBoxOutputData_RMV.SuspendLayout();
            SuspendLayout();
            // 
            // labelExpression_RMV
            // 
            resources.ApplyResources(labelExpression_RMV, "labelExpression_RMV");
            labelExpression_RMV.Name = "labelExpression_RMV";
            labelExpression_RMV.Click += label1_Click;
            // 
            // labelResult_RMV
            // 
            resources.ApplyResources(labelResult_RMV, "labelResult_RMV");
            labelResult_RMV.Name = "labelResult_RMV";
            labelResult_RMV.Click += label2_Click;
            // 
            // buttonCalculate_RMV_Click
            // 
            resources.ApplyResources(buttonCalculate_RMV_Click, "buttonCalculate_RMV_Click");
            buttonCalculate_RMV_Click.Name = "buttonCalculate_RMV_Click";
            buttonCalculate_RMV_Click.UseVisualStyleBackColor = true;
            buttonCalculate_RMV_Click.Click += button1_Click;
            // 
            // textBoxInputX_RMV
            // 
            resources.ApplyResources(textBoxInputX_RMV, "textBoxInputX_RMV");
            textBoxInputX_RMV.Name = "textBoxInputX_RMV";
            // 
            // textBoxResult_RMV
            // 
            resources.ApplyResources(textBoxResult_RMV, "textBoxResult_RMV");
            textBoxResult_RMV.Name = "textBoxResult_RMV";
            textBoxResult_RMV.Click += textBoxResult_RMV_Click;
            // 
            // labelTitle_RMV
            // 
            resources.ApplyResources(labelTitle_RMV, "labelTitle_RMV");
            labelTitle_RMV.Name = "labelTitle_RMV";
            labelTitle_RMV.Click += labelTitle_RMV_Click;
            // 
            // labelInputX_RMV
            // 
            resources.ApplyResources(labelInputX_RMV, "labelInputX_RMV");
            labelInputX_RMV.Name = "labelInputX_RMV";
            labelInputX_RMV.Click += labelInputX_RMV_Click;
            // 
            // groupBoxCondition_RMV
            // 
            groupBoxCondition_RMV.Controls.Add(labelTitle_RMV);
            groupBoxCondition_RMV.Controls.Add(labelExpression_RMV);
            resources.ApplyResources(groupBoxCondition_RMV, "groupBoxCondition_RMV");
            groupBoxCondition_RMV.Name = "groupBoxCondition_RMV";
            groupBoxCondition_RMV.TabStop = false;
            // 
            // groupBoxInputData_RMV
            // 
            groupBoxInputData_RMV.Controls.Add(labelInputX_RMV);
            groupBoxInputData_RMV.Controls.Add(textBoxInputX_RMV);
            resources.ApplyResources(groupBoxInputData_RMV, "groupBoxInputData_RMV");
            groupBoxInputData_RMV.Name = "groupBoxInputData_RMV";
            groupBoxInputData_RMV.TabStop = false;
            // 
            // groupBoxOutputData_RMV
            // 
            groupBoxOutputData_RMV.Controls.Add(labelResult_RMV);
            groupBoxOutputData_RMV.Controls.Add(textBoxResult_RMV);
            resources.ApplyResources(groupBoxOutputData_RMV, "groupBoxOutputData_RMV");
            groupBoxOutputData_RMV.Name = "groupBoxOutputData_RMV";
            groupBoxOutputData_RMV.TabStop = false;
            // 
            // buttonHelp_RMV
            // 
            resources.ApplyResources(buttonHelp_RMV, "buttonHelp_RMV");
            buttonHelp_RMV.Name = "buttonHelp_RMV";
            buttonHelp_RMV.UseVisualStyleBackColor = true;
            buttonHelp_RMV.Click += buttonHelp_RMV_Click;
            // 
            // FormMain_RMV
            // 
            resources.ApplyResources(this, "$this");
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(buttonHelp_RMV);
            Controls.Add(buttonCalculate_RMV_Click);
            Controls.Add(groupBoxOutputData_RMV);
            Controls.Add(groupBoxInputData_RMV);
            Controls.Add(groupBoxCondition_RMV);
            Name = "FormMain_RMV";
            Load += FormMain_Load;
            groupBoxCondition_RMV.ResumeLayout(false);
            groupBoxCondition_RMV.PerformLayout();
            groupBoxInputData_RMV.ResumeLayout(false);
            groupBoxInputData_RMV.PerformLayout();
            groupBoxOutputData_RMV.ResumeLayout(false);
            groupBoxOutputData_RMV.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label labelExpression_RMV;
        private Label labelResult_RMV;
        private Button buttonCalculate_RMV_Click;
        private TextBox textBoxInputX_RMV;
        private Label textBoxResult_RMV;
        private Label labelTitle_RMV;
        private Label labelInputX_RMV;
        private GroupBox groupBoxCondition_RMV;
        private GroupBox groupBoxInputData_RMV;
        private GroupBox groupBoxOutputData_RMV;
        private Button buttonHelp_RMV;
    }
}
