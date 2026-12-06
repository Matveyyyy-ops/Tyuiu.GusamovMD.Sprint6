namespace Tyuiu.GusamovMD.Sprint6.Task4.V15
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
            textBoxStop = new TextBox();
            textBoxResult = new TextBox();
            textBoxStart = new TextBox();
            buttonDone = new Button();
            SuspendLayout();
            // 
            // labelCondition
            // 
            labelCondition.AutoSize = true;
            labelCondition.Location = new Point(675, 23);
            labelCondition.Name = "labelCondition";
            labelCondition.Size = new Size(38, 15);
            labelCondition.TabIndex = 0;
            labelCondition.Text = "label1";
            // 
            // labelFormula
            // 
            labelFormula.AutoSize = true;
            labelFormula.Location = new Point(675, 49);
            labelFormula.Name = "labelFormula";
            labelFormula.Size = new Size(38, 15);
            labelFormula.TabIndex = 1;
            labelFormula.Text = "label2";
            // 
            // labelStart
            // 
            labelStart.AutoSize = true;
            labelStart.Location = new Point(675, 71);
            labelStart.Name = "labelStart";
            labelStart.Size = new Size(38, 15);
            labelStart.TabIndex = 2;
            labelStart.Text = "label3";
            // 
            // labelStop
            // 
            labelStop.AutoSize = true;
            labelStop.Location = new Point(675, 108);
            labelStop.Name = "labelStop";
            labelStop.Size = new Size(38, 15);
            labelStop.TabIndex = 3;
            labelStop.Text = "label4";
            // 
            // labelResult
            // 
            labelResult.AutoSize = true;
            labelResult.Location = new Point(675, 140);
            labelResult.Name = "labelResult";
            labelResult.Size = new Size(38, 15);
            labelResult.TabIndex = 4;
            labelResult.Text = "label5";
            // 
            // textBoxStop
            // 
            textBoxStop.Location = new Point(544, 63);
            textBoxStop.Name = "textBoxStop";
            textBoxStop.Size = new Size(100, 23);
            textBoxStop.TabIndex = 5;
            // 
            // textBoxResult
            // 
            textBoxResult.Location = new Point(544, 100);
            textBoxResult.Name = "textBoxResult";
            textBoxResult.Size = new Size(100, 23);
            textBoxResult.TabIndex = 6;
            // 
            // textBoxStart
            // 
            textBoxStart.Location = new Point(544, 34);
            textBoxStart.Name = "textBoxStart";
            textBoxStart.Size = new Size(100, 23);
            textBoxStart.TabIndex = 7;
            // 
            // buttonDone
            // 
            buttonDone.Location = new Point(556, 170);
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
            Controls.Add(textBoxStart);
            Controls.Add(textBoxResult);
            Controls.Add(textBoxStop);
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
        private TextBox textBoxStop;
        private TextBox textBoxResult;
        private TextBox textBoxStart;
        private Button buttonDone;
    }
}
