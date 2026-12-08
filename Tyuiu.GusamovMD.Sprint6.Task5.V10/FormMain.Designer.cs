namespace Tyuiu.GusamovMD.Sprint6.Task5.V10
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
            buttonLoadFile = new Button();
            dataGridViewNums = new DataGridView();
            panelGraph = new Panel();
            ((System.ComponentModel.ISupportInitialize)dataGridViewNums).BeginInit();
            SuspendLayout();
            // 
            // buttonLoadFile
            // 
            buttonLoadFile.Location = new Point(370, 329);
            buttonLoadFile.Name = "buttonLoadFile";
            buttonLoadFile.Size = new Size(75, 23);
            buttonLoadFile.TabIndex = 0;
            buttonLoadFile.Text = "button1";
            buttonLoadFile.UseVisualStyleBackColor = true;
            // 
            // dataGridViewNums
            // 
            dataGridViewNums.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewNums.Location = new Point(94, 80);
            dataGridViewNums.Name = "dataGridViewNums";
            dataGridViewNums.Size = new Size(261, 229);
            dataGridViewNums.TabIndex = 1;
            // 
            // panelGraph
            // 
            panelGraph.BackColor = Color.White;
            panelGraph.BorderStyle = BorderStyle.FixedSingle;
            panelGraph.Location = new Point(458, 80);
            panelGraph.Name = "panelGraph";
            panelGraph.Size = new Size(261, 229);
            panelGraph.TabIndex = 2;
            panelGraph.Paint += this.panelGraph_Paint;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dataGridViewNums);
            Controls.Add(panelGraph);
            Controls.Add(buttonLoadFile);
            Name = "FormMain";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridViewNums).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Button buttonLoadFile;
        private DataGridView dataGridViewNums;
        private Panel panelGraph;
    }
}
