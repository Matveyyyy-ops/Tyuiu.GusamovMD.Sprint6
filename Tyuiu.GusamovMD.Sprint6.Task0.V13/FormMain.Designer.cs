namespace Tyuiu.GusamovMD.Sprint6.Task0.V13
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
            label1 = new Label();
            textBoxVarX = new TextBox();
            textBoxResult = new TextBox();
            label2 = new Label();
            label3 = new Label();
            buttonDone = new Button();
            labelVarX = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(23, 24);
            label1.Name = "label1";
            label1.Size = new Size(186, 15);
            label1.TabIndex = 0;
            label1.Text = "Вычислить выражение при x =3 ";
            // 
            // textBoxVarX
            // 
            textBoxVarX.Location = new Point(586, 177);
            textBoxVarX.Name = "textBoxVarX";
            textBoxVarX.Size = new Size(100, 23);
            textBoxVarX.TabIndex = 1;
            textBoxVarX.Text = "3";
            // 
            // textBoxResult
            // 
            textBoxResult.Location = new Point(586, 226);
            textBoxResult.Name = "textBoxResult";
            textBoxResult.ReadOnly = true;
            textBoxResult.Size = new Size(100, 23);
            textBoxResult.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(315, 274);
            label2.Name = "label2";
            label2.Size = new Size(69, 15);
            label2.TabIndex = 3;
            label2.Text = "Уравнение:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(146, 247);
            label3.Name = "label3";
            label3.Size = new Size(63, 15);
            label3.TabIndex = 4;
            label3.Text = "Результат:";
            // 
            // buttonDone
            // 
            buttonDone.Location = new Point(12, 381);
            buttonDone.Name = "buttonDone";
            buttonDone.Size = new Size(776, 57);
            buttonDone.TabIndex = 5;
            buttonDone.Text = "вычислить";
            buttonDone.UseVisualStyleBackColor = true;
            // 
            // labelVarX
            // 
            labelVarX.AutoSize = true;
            labelVarX.Location = new Point(44, 334);
            labelVarX.Name = "labelVarX";
            labelVarX.Size = new Size(89, 15);
            labelVarX.TabIndex = 6;
            labelVarX.Text = "Переменная X:";
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(labelVarX);
            Controls.Add(buttonDone);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(textBoxResult);
            Controls.Add(textBoxVarX);
            Controls.Add(label1);
            Name = "FormMain";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox textBoxVarX;
        private TextBox textBoxResult;
        private Label label2;
        private Label label3;
        private Button buttonDone;
        private Label labelVarX;
    }
}
