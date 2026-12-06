namespace Tyuiu.GusamovMD.Sprint6.Task2.V4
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
            textBoxStart = new TextBox();
            textBoxStop = new TextBox();
            buttonDone = new Button();
            dataGridView1 = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // labelCondition
            // 
            labelCondition.AutoSize = true;
            labelCondition.Location = new Point(688, 101);
            labelCondition.Name = "labelCondition";
            labelCondition.Size = new Size(38, 15);
            labelCondition.TabIndex = 0;
            labelCondition.Text = "label1";
            // 
            // labelFormula
            // 
            labelFormula.AutoSize = true;
            labelFormula.Location = new Point(688, 128);
            labelFormula.Name = "labelFormula";
            labelFormula.Size = new Size(38, 15);
            labelFormula.TabIndex = 1;
            labelFormula.Text = "label2";
            // 
            // labelStart
            // 
            labelStart.AutoSize = true;
            labelStart.Location = new Point(688, 154);
            labelStart.Name = "labelStart";
            labelStart.Size = new Size(38, 15);
            labelStart.TabIndex = 2;
            labelStart.Text = "label3";
            // 
            // labelStop
            // 
            labelStop.AutoSize = true;
            labelStop.Location = new Point(688, 187);
            labelStop.Name = "labelStop";
            labelStop.Size = new Size(38, 15);
            labelStop.TabIndex = 3;
            labelStop.Text = "label4";
            // 
            // textBoxStart
            // 
            textBoxStart.Location = new Point(550, 93);
            textBoxStart.Name = "textBoxStart";
            textBoxStart.Size = new Size(100, 23);
            textBoxStart.TabIndex = 4;
            // 
            // textBoxStop
            // 
            textBoxStop.Location = new Point(550, 128);
            textBoxStop.Name = "textBoxStop";
            textBoxStop.Size = new Size(100, 23);
            textBoxStop.TabIndex = 5;
            // 
            // buttonDone
            // 
            buttonDone.Location = new Point(416, 92);
            buttonDone.Name = "buttonDone";
            buttonDone.Size = new Size(75, 23);
            buttonDone.TabIndex = 6;
            buttonDone.Text = "button1";
            buttonDone.UseVisualStyleBackColor = true;
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(12, 19);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.Size = new Size(240, 150);
            dataGridView1.TabIndex = 7;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dataGridView1);
            Controls.Add(buttonDone);
            Controls.Add(textBoxStop);
            Controls.Add(textBoxStart);
            Controls.Add(labelStop);
            Controls.Add(labelStart);
            Controls.Add(labelFormula);
            Controls.Add(labelCondition);
            Name = "FormMain";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelCondition;
        private Label labelFormula;
        private Label labelStart;
        private Label labelStop;
        private TextBox textBoxStart;
        private TextBox textBoxStop;
        private Button buttonDone;
        private DataGridView dataGridView1;
    }
}
