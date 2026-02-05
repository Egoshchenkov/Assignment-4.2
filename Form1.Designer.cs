namespace Assignment_4._2
{
    partial class Form1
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
            studentsGrid = new DataGridView();
            btnAdd = new Button();
            btnDelete = new Button();
            ((System.ComponentModel.ISupportInitialize)studentsGrid).BeginInit();
            SuspendLayout();
            // 
            // studentsGrid
            // 
            studentsGrid.BackgroundColor = SystemColors.Control;
            studentsGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            studentsGrid.Location = new Point(101, 67);
            studentsGrid.Name = "studentsGrid";
            studentsGrid.RowHeadersWidth = 51;
            studentsGrid.Size = new Size(870, 197);
            studentsGrid.TabIndex = 1;
            studentsGrid.CellContentClick += studentsGrid_CellContentClick;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = SystemColors.Control;
            btnAdd.Location = new Point(218, 323);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(166, 29);
            btnAdd.TabIndex = 2;
            btnAdd.Text = "Add student";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += button1_Click;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = SystemColors.Control;
            btnDelete.Location = new Point(718, 323);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(150, 29);
            btnDelete.TabIndex = 3;
            btnDelete.Text = "Delete student";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(1091, 425);
            Controls.Add(btnDelete);
            Controls.Add(btnAdd);
            Controls.Add(studentsGrid);
            Name = "Form1";
            Text = "Assignment 4.2";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)studentsGrid).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Label label1;
        private DataGridView studentsGrid;
        private Button btnAdd;
        private Button btnDelete;
    }
}
