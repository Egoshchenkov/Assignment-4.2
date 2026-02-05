using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.IO;
using System.Linq;

namespace Assignment_4._2
{
    public partial class AddStudent : Form
    {
        public AddStudent()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if(textFirstName.Text != string.Empty && 
                textLastName.Text != string.Empty && 
                textAddress.Text != string.Empty &&
                textGPA.Text != string.Empty)
            {
                Student student = new Student();
                student.Id = int.Parse(textBox1.Text);
                student.FirstName = textFirstName.Text;
                student.LastName = textLastName.Text;
                student.Address = textAddress.Text;
                student.GPA = double.Parse(textGPA.Text);
                student.MonthOfAdmission = (MonthOfAdmission)(comboStudent.SelectedIndex);
                Data.students.Add(student);
                MessageBox.Show("Record added!");

                Data.UpdateBestStudentFile();

                this.DialogResult = DialogResult.OK; 
                this.Close();
            } else
            {
                MessageBox.Show("Input should not be empty!");
            }
            
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_Validating(object sender, CancelEventArgs e)
        {
            if (textBox1.TextLength != 0)
            {
                int val;
                if (!int.TryParse(textBox1.Text, out val) || val <= 0)
                {
                    MessageBox.Show("Please enter a valid number!");
                    e.Cancel = true;
                    textBox1.Clear();
                }
            }
        }

        private void AddStudent_Load(object sender, EventArgs e)
        {
            comboStudent.DataSource = Enum.GetValues(typeof(MonthOfAdmission));
        }
    }
}
