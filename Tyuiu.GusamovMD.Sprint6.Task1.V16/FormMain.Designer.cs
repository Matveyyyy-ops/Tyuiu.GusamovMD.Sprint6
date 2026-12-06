namespace Tyuiu.GusamovMD.Sprint6.Task1.V16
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
            labelCondition = new Label();
            labelFormula = new Label();
            labelStart = new Label();
            labelStop = new Label();
            labelResult = new Label();
            textBoxStart = new TextBox();
            textBoxStop = new TextBox();
            textBoxResult = new TextBox();
            buttonDone = new Button();
            SuspendLayout();
            // 
            // labelCondition
            // 
            labelCondition.AutoSize = true;
            labelCondition.Location = new Point(217, 41);
            labelCondition.Name = "labelCondition";
            labelCondition.Size = new Size(53, 15);
            labelCondition.TabIndex = 0;
            labelCondition.Text = "Условие";
            // 
            // labelFormula
            // 
            labelFormula.AutoSize = true;
            labelFormula.Location = new Point(64, 27);
            labelFormula.Name = "labelFormula";
            labelFormula.Size = new Size(76, 15);
            labelFormula.TabIndex = 1;
            labelFormula.Text = "labelFormula";
            // 
            // labelStart
            // 
            labelStart.AutoSize = true;
            labelStart.Location = new Point(35, 59);
            labelStart.Name = "labelStart";
            labelStart.Size = new Size(56, 15);
            labelStart.TabIndex = 2;
            labelStart.Text = "labelStart";
            // 
            // labelStop
            // 
            labelStop.AutoSize = true;
            labelStop.Location = new Point(132, 80);
            labelStop.Name = "labelStop";
            labelStop.Size = new Size(56, 15);
            labelStop.TabIndex = 3;
            labelStop.Text = "labelStop";
            // 
            // labelResult
            // 
            labelResult.AutoSize = true;
            labelResult.Location = new Point(266, 158);
            labelResult.Name = "labelResult";
            labelResult.Size = new Size(38, 15);
            labelResult.TabIndex = 4;
            labelResult.Text = "label1";
            // 
            // textBoxStart
            // 
            textBoxStart.Location = new Point(475, 110);
            textBoxStart.Name = "textBoxStart";
            textBoxStart.Size = new Size(100, 23);
            textBoxStart.TabIndex = 5;
            textBoxStart.Text = "-5";
            // 
            // textBoxStop
            // 
            textBoxStop.Location = new Point(475, 158);
            textBoxStop.Name = "textBoxStop";
            textBoxStop.Size = new Size(100, 23);
            textBoxStop.TabIndex = 6;
            textBoxStop.Text = "5";
            // 
            // textBoxResult
            // 
            textBoxResult.Location = new Point(475, 218);
            textBoxResult.Name = "textBoxResult";
            textBoxResult.Size = new Size(100, 23);
            textBoxResult.TabIndex = 7;
            // 
            // buttonDone
            // 
            buttonDone.Location = new Point(489, 306);
            buttonDone.Name = "buttonDone";
            buttonDone.Size = new Size(75, 23);
            buttonDone.TabIndex = 8;
            buttonDone.Text = "button1";
            buttonDone.UseVisualStyleBackColor = true;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(buttonDone);
            Controls.Add(textBoxResult);
            Controls.Add(textBoxStop);
            Controls.Add(textBoxStart);
            Controls.Add(labelResult);
            Controls.Add(labelStop);
            Controls.Add(labelStart);
            Controls.Add(labelFormula);
            Controls.Add(labelCondition);
            Name = "FormMain";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelCondition;
        private Label labelFormula;
        private Label labelStart;
        private Label labelStop;
        private Label labelResult;
        private TextBox textBoxStart;
        private TextBox textBoxStop;
        private TextBox textBoxResult;
        private Button buttonDone;
    }
}
