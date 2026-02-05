using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Assignment_4._2
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        private void btnSignIn_Click(object sender, EventArgs e)
        {
            if (textPassword.Text.Length <= 0 || textUsername.Text.Length <= 0)
            {
                MessageBox.Show("Input should not be empty!");
                return;
            }

            string password;

            if (Data.accounts.TryGetValue(textUsername.Text, out password))
            {
                if (password == textPassword.Text)
                {
                    DialogResult = DialogResult.OK;
                    this.Close();
                    

                }
                else
                {
                    MessageBox.Show("Wrong password!");
                }
            }
            else
            {
                MessageBox.Show("Wrong username or password!");
            }
        }
    }
}
