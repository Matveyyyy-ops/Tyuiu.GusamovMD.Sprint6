namespace Tyuiu.GusamovMD.Sprint6.Task6.V28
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
            textBoxOut = new TextBox();
            textBoxIn = new TextBox();
            buttonOpenFile = new Button();
            openFileDialogTask = new OpenFileDialog();
            SuspendLayout();
            // 
            // textBoxOut
            // 
            textBoxOut.Location = new Point(491, 106);
            textBoxOut.Multiline = true;
            textBoxOut.Name = "textBoxOut";
            textBoxOut.ScrollBars = ScrollBars.Vertical;
            textBoxOut.Size = new Size(100, 23);
            textBoxOut.TabIndex = 0;
            // 
            // textBoxIn
            // 
            textBoxIn.Location = new Point(491, 62);
            textBoxIn.Multiline = true;
            textBoxIn.Name = "textBoxIn";
            textBoxIn.ScrollBars = ScrollBars.Vertical;
            textBoxIn.Size = new Size(100, 23);
            textBoxIn.TabIndex = 1;
            // 
            // buttonOpenFile
            // 
            buttonOpenFile.Location = new Point(248, 159);
            buttonOpenFile.Name = "buttonOpenFile";
            buttonOpenFile.Size = new Size(75, 23);
            buttonOpenFile.TabIndex = 2;
            buttonOpenFile.Text = "button1";
            buttonOpenFile.UseVisualStyleBackColor = true;
            buttonOpenFile.Click += buttonOpenFile_Click;
            // 
            // openFileDialogTask
            // 
            openFileDialogTask.FileName = "openFileDialog1";
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(buttonOpenFile);
            Controls.Add(textBoxIn);
            Controls.Add(textBoxOut);
            Name = "FormMain";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBoxOut;
        private TextBox textBoxIn;
        private Button buttonOpenFile;
        private OpenFileDialog openFileDialogTask;
    }
}
