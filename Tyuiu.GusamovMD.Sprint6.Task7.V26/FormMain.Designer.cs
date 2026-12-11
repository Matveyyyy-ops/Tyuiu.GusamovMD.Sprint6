namespace Tyuiu.GusamovMD.Sprint6.Task7.V26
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
            components = new System.ComponentModel.Container();
            buttonOpenFile = new Button();
            buttonSaveFile = new Button();
            buttonHelp = new Button();
            labelCondition = new Label();
            labelIn = new Label();
            labelOut = new Label();
            dataGridViewOut = new DataGridView();
            Column3 = new DataGridViewTextBoxColumn();
            Column4 = new DataGridViewTextBoxColumn();
            dataGridViewIn = new DataGridView();
            Column1 = new DataGridViewTextBoxColumn();
            Column2 = new DataGridViewTextBoxColumn();
            openFileDialogTask = new OpenFileDialog();
            saveFileDialogTask = new SaveFileDialog();
            toolTipTask = new ToolTip(components);
            ((System.ComponentModel.ISupportInitialize)dataGridViewOut).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewIn).BeginInit();
            SuspendLayout();
            // 
            // buttonOpenFile
            // 
            buttonOpenFile.Location = new Point(60, 41);
            buttonOpenFile.Name = "buttonOpenFile";
            buttonOpenFile.Size = new Size(131, 59);
            buttonOpenFile.TabIndex = 0;
            buttonOpenFile.Text = " Открыть";
            buttonOpenFile.UseVisualStyleBackColor = true;
            buttonOpenFile.Click += this.buttonOpenFile_Click;
            // 
            // buttonSaveFile
            // 
            buttonSaveFile.Location = new Point(224, 41);
            buttonSaveFile.Name = "buttonSaveFile";
            buttonSaveFile.Size = new Size(131, 59);
            buttonSaveFile.TabIndex = 1;
            buttonSaveFile.Text = "Сохранить";
            buttonSaveFile.UseVisualStyleBackColor = true;
            this.buttonOpenFile.Click += new System.EventHandler(this.buttonOpenFile_Click);
            // 
            // buttonHelp
            // 
            buttonHelp.Location = new Point(389, 41);
            buttonHelp.Name = "buttonHelp";
            buttonHelp.Size = new Size(130, 59);
            buttonHelp.TabIndex = 2;
            buttonHelp.Text = "Справка";
            buttonHelp.UseVisualStyleBackColor = true;
            // 
            // labelCondition
            // 
            labelCondition.AutoSize = true;
            labelCondition.Location = new Point(60, 129);
            labelCondition.Name = "labelCondition";
            labelCondition.Size = new Size(507, 15);
            labelCondition.TabIndex = 3;
            labelCondition.Text = "Условие задания: заменить во втором столбце положительные значения больше 5 на 222.";
            // 
            // labelIn
            // 
            labelIn.AutoSize = true;
            labelIn.Location = new Point(60, 249);
            labelIn.Name = "labelIn";
            labelIn.Size = new Size(36, 15);
            labelIn.TabIndex = 4;
            labelIn.Text = "Ввод:";
            // 
            // labelOut
            // 
            labelOut.AutoSize = true;
            labelOut.Location = new Point(452, 249);
            labelOut.Name = "labelOut";
            labelOut.Size = new Size(45, 15);
            labelOut.TabIndex = 5;
            labelOut.Text = "Вывод:";
            // 
            // dataGridViewOut
            // 
            dataGridViewOut.AllowUserToAddRows = false;
            dataGridViewOut.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewOut.BackgroundColor = Color.White;
            dataGridViewOut.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewOut.Columns.AddRange(new DataGridViewColumn[] { Column3, Column4 });
            dataGridViewOut.Location = new Point(452, 267);
            dataGridViewOut.Name = "dataGridViewOut";
            dataGridViewOut.ReadOnly = true;
            dataGridViewOut.Size = new Size(282, 171);
            dataGridViewOut.TabIndex = 6;
            // 
            // Column3
            // 
            Column3.HeaderText = "№ строки";
            Column3.Name = "Column3";
            Column3.ReadOnly = true;
            // 
            // Column4
            // 
            Column4.HeaderText = "Значение";
            Column4.Name = "Column4";
            Column4.ReadOnly = true;
            // 
            // dataGridViewIn
            // 
            dataGridViewIn.AllowUserToAddRows = false;
            dataGridViewIn.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewIn.BackgroundColor = Color.White;
            dataGridViewIn.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewIn.Columns.AddRange(new DataGridViewColumn[] { Column1, Column2 });
            dataGridViewIn.GridColor = Color.Black;
            dataGridViewIn.Location = new Point(60, 267);
            dataGridViewIn.Name = "dataGridViewIn";
            dataGridViewIn.ReadOnly = true;
            dataGridViewIn.Size = new Size(295, 171);
            dataGridViewIn.TabIndex = 7;
            // 
            // Column1
            // 
            Column1.HeaderText = "№ строки";
            Column1.Name = "Column1";
            Column1.ReadOnly = true;
            // 
            // Column2
            // 
            Column2.HeaderText = "Значение";
            Column2.Name = "Column2";
            Column2.ReadOnly = true;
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
            Controls.Add(dataGridViewIn);
            Controls.Add(dataGridViewOut);
            Controls.Add(labelOut);
            Controls.Add(labelIn);
            Controls.Add(labelCondition);
            Controls.Add(buttonHelp);
            Controls.Add(buttonSaveFile);
            Controls.Add(buttonOpenFile);
            Name = "FormMain";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)dataGridViewOut).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewIn).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button buttonOpenFile;
        private Button buttonSaveFile;
        private Button buttonHelp;
        private Label labelCondition;
        private Label labelIn;
        private Label labelOut;
        private DataGridView dataGridViewOut;
        private DataGridView dataGridViewIn;
        private OpenFileDialog openFileDialogTask;
        private SaveFileDialog saveFileDialogTask;
        private ToolTip toolTipTask;
        private DataGridViewTextBoxColumn Column3;
        private DataGridViewTextBoxColumn Column4;
        private DataGridViewTextBoxColumn Column1;
        private DataGridViewTextBoxColumn Column2;
    }
}
