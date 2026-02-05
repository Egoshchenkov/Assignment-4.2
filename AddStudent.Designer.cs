namespace Assignment_4._2
{
    partial class AddStudent
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            labelGPA = new Label();
            comboStudent = new ComboBox();
            label6 = new Label();
            textBox1 = new TextBox();
            textLastName = new TextBox();
            textFirstName = new TextBox();
            textAddress = new TextBox();
            textGPA = new TextBox();
            btnAdd = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = SystemColors.ActiveCaption;
            label1.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ActiveCaptionText;
            label1.Location = new Point(367, 68);
            label1.Name = "label1";
            label1.Size = new Size(29, 25);
            label1.TabIndex = 0;
            label1.Text = "Id";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(367, 111);
            label2.Name = "label2";
            label2.Size = new Size(100, 25);
            label2.TabIndex = 1;
            label2.Text = "First name";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(367, 211);
            label3.Name = "label3";
            label3.Size = new Size(80, 25);
            label3.TabIndex = 2;
            label3.Text = "Address";
            label3.Click += label3_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(367, 160);
            label4.Name = "label4";
            label4.Size = new Size(98, 25);
            label4.TabIndex = 3;
            label4.Text = "Last name";
            label4.Click += label4_Click;
            // 
            // labelGPA
            // 
            labelGPA.AutoSize = true;
            labelGPA.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelGPA.Location = new Point(367, 254);
            labelGPA.Name = "labelGPA";
            labelGPA.Size = new Size(48, 25);
            labelGPA.TabIndex = 4;
            labelGPA.Text = "GPA";
            // 
            // comboStudent
            // 
            comboStudent.FormattingEnabled = true;
            comboStudent.Location = new Point(716, 300);
            comboStudent.Name = "comboStudent";
            comboStudent.Size = new Size(161, 28);
            comboStudent.TabIndex = 5;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(367, 300);
            label6.Name = "label6";
            label6.Size = new Size(182, 25);
            label6.TabIndex = 6;
            label6.Text = "Month of admission";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(716, 68);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(161, 27);
            textBox1.TabIndex = 7;
            textBox1.TextChanged += textBox1_TextChanged;
            textBox1.Validating += textBox1_Validating;
            // 
            // textLastName
            // 
            textLastName.Location = new Point(716, 160);
            textLastName.Name = "textLastName";
            textLastName.Size = new Size(161, 27);
            textLastName.TabIndex = 8;
            // 
            // textFirstName
            // 
            textFirstName.Location = new Point(716, 111);
            textFirstName.Name = "textFirstName";
            textFirstName.Size = new Size(161, 27);
            textFirstName.TabIndex = 9;
            // 
            // textAddress
            // 
            textAddress.Location = new Point(716, 211);
            textAddress.Name = "textAddress";
            textAddress.Size = new Size(161, 27);
            textAddress.TabIndex = 10;
            // 
            // textGPA
            // 
            textGPA.Location = new Point(716, 254);
            textGPA.Name = "textGPA";
            textGPA.Size = new Size(161, 27);
            textGPA.TabIndex = 11;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(571, 367);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(104, 38);
            btnAdd.TabIndex = 12;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += button1_Click;
            // 
            // AddStudent
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(1176, 447);
            Controls.Add(btnAdd);
            Controls.Add(textGPA);
            Controls.Add(textAddress);
            Controls.Add(textFirstName);
            Controls.Add(textLastName);
            Controls.Add(textBox1);
            Controls.Add(label6);
            Controls.Add(comboStudent);
            Controls.Add(labelGPA);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "AddStudent";
            Text = "AddStudent";
            Load += AddStudent_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label labelGPA;
        private ComboBox comboStudent;
        private Label label6;
        private TextBox textBox1;
        private TextBox textLastName;
        private TextBox textFirstName;
        private TextBox textAddress;
        private TextBox textGPA;
        private Button btnAdd;
    }
}