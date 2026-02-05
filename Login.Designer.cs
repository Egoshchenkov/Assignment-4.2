namespace Assignment_4._2
{
    partial class Login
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
            btnSignIn = new Button();
            textUsername = new TextBox();
            labelUserName = new Label();
            labelPassword = new Label();
            textPassword = new TextBox();
            SuspendLayout();
            // 
            // btnSignIn
            // 
            btnSignIn.Location = new Point(633, 278);
            btnSignIn.Name = "btnSignIn";
            btnSignIn.Size = new Size(127, 47);
            btnSignIn.TabIndex = 0;
            btnSignIn.Text = "Sign in";
            btnSignIn.UseVisualStyleBackColor = true;
            btnSignIn.Click += btnSignIn_Click;
            // 
            // textUsername
            // 
            textUsername.Location = new Point(612, 158);
            textUsername.Name = "textUsername";
            textUsername.Size = new Size(194, 27);
            textUsername.TabIndex = 1;
            // 
            // labelUserName
            // 
            labelUserName.AutoSize = true;
            labelUserName.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelUserName.Location = new Point(477, 152);
            labelUserName.Name = "labelUserName";
            labelUserName.Size = new Size(121, 31);
            labelUserName.TabIndex = 2;
            labelUserName.Text = "Username";
            // 
            // labelPassword
            // 
            labelPassword.AutoSize = true;
            labelPassword.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelPassword.Location = new Point(477, 205);
            labelPassword.Name = "labelPassword";
            labelPassword.Size = new Size(114, 31);
            labelPassword.TabIndex = 3;
            labelPassword.Text = "Password";
            // 
            // textPassword
            // 
            textPassword.Location = new Point(612, 211);
            textPassword.Name = "textPassword";
            textPassword.PasswordChar = '*';
            textPassword.Size = new Size(194, 27);
            textPassword.TabIndex = 4;
            // 
            // Login
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(1290, 450);
            Controls.Add(textPassword);
            Controls.Add(labelPassword);
            Controls.Add(labelUserName);
            Controls.Add(textUsername);
            Controls.Add(btnSignIn);
            Name = "Login";
            Text = "Login";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnSignIn;
        private TextBox textUsername;
        private Label labelUserName;
        private Label labelPassword;
        private TextBox textPassword;
    }
}