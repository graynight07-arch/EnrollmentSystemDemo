using System;
//using System.Collections.Generic;
//using System.ComponentModel;
//using System.Data;
//using System.Drawing;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data;

namespace EnrollmentSystemDemo
{
    public partial class FrmStudent : Form
    {
        public FrmStudent()
        {
            InitializeComponent();
            LoadStudents();
        }

        private void LoadStudents()
        {
            dataGridView1.DataSource = DatabaseHelper.GetStudents();
            dataGridView1.ClearSelection();
        }
        private void ClearInputs()
        {
            txtStudentNumber.Text = "";
            txtFullName.Text = "";
            txtCourse.Text = "";
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            DatabaseHelper.AddStudent(txtStudentNumber.Text.Trim(), txtFullName.Text.Trim(), txtCourse.Text.Trim());
            MessageBox.Show("Student added.");
            LoadStudents();
            ClearInputs();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0) return;
            int id = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["Id"].Value);
            DatabaseHelper.DeleteStudent(id);
            MessageBox.Show("Student deleted.");
            LoadStudents();
            ClearInputs();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0) return;
            int id = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["Id"].Value);
            DatabaseHelper.UpdateStudent(id, txtStudentNumber.Text.Trim(), txtFullName.Text.Trim(), txtCourse.Text.Trim());
            MessageBox.Show("Student updated.");
            LoadStudents();
            ClearInputs();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadStudents();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0) return;
            var row = dataGridView1.SelectedRows[0];
            txtStudentNumber.Text = row.Cells["StudentNumber"].Value?.ToString();
            txtFullName.Text = row.Cells["FullName"].Value?.ToString();
            txtCourse.Text = row.Cells["Course"].Value?.ToString();
        }
    }
}
