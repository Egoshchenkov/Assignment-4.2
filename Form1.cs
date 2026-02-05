namespace Assignment_4._2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            studentsGrid.DataSource = Data.students;
        }

        private void RefreshGrid()
        {
            studentsGrid.DataSource = null;
            studentsGrid.DataSource = Data.students;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            using AddStudent addStudent = new AddStudent();

            if (addStudent.ShowDialog() == DialogResult.OK)
            {
                RefreshGrid(); 
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show("Are you sure?", "Warning", MessageBoxButtons.YesNo);
            if (result == DialogResult.Yes)
            {
                Data.students.RemoveAt(studentsGrid.CurrentRow.Index);
                RefreshGrid();
            }

            Data.UpdateBestStudentFile();
        }

        private void studentsGrid_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
