using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MarsColonization
{
    public partial class ColonistJobAssignmentForm : Form
    {
        public ColonistJobAssignmentForm()
        {
            InitializeComponent();
            LoadColonists();
            LoadJobs();
            LoadAssignments();
        }
        private void LoadColonists()
        {
            using (SqlConnection conn = DatabaseConnection.GetConnection())
            {
                conn.Open();
                using (SqlDataAdapter adapter = new SqlDataAdapter("SELECT ColonistID, FirstName + ' ' + Surname AS FullName FROM Colonist", conn))
                {
                    DataTable colonistTable = new DataTable();
                    adapter.Fill(colonistTable);
                    colonistComboBox.DataSource = colonistTable;
                    colonistComboBox.DisplayMember = "FullName";
                    colonistComboBox.ValueMember = "ColonistID";
                }
            }
        }

        private void LoadJobs()
        {
            using (SqlConnection conn = DatabaseConnection.GetConnection())
            {
                conn.Open();
                using (SqlDataAdapter adapter = new SqlDataAdapter("SELECT JobID, JobName FROM Job", conn))
                {
                    DataTable jobTable = new DataTable();
                    adapter.Fill(jobTable);
                    jobComboBox.DataSource = jobTable;
                    jobComboBox.DisplayMember = "JobName";
                    jobComboBox.ValueMember = "JobID";
                }
            }
        }

        private void LoadAssignments()
        {
            using (SqlConnection conn = DatabaseConnection.GetConnection())
            {
                conn.Open();
                string query = @"SELECT c.FirstName + ' ' + c.Surname AS ColonistName, j.JobName, cj.AssignmentDate 
                             FROM Colonist_Job cj
                             JOIN Colonist c ON cj.ColonistID = c.ColonistID
                             JOIN Job j ON cj.JobID = j.JobID";
                using (SqlDataAdapter adapter = new SqlDataAdapter(query, conn))
                {
                    DataTable assignmentTable = new DataTable();
                    adapter.Fill(assignmentTable);
                    assignmentDataGridView.DataSource = assignmentTable;
                    assignmentDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                }
            }
        }
        private void assignButton_Click(object sender, EventArgs e)
        {
            if (colonistComboBox.SelectedIndex == -1 || jobComboBox.SelectedIndex == -1)
            {
                MessageBox.Show("Please select both a colonist and a job.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                using (SqlConnection conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    string query = "INSERT INTO Colonist_Job (ColonistID, JobID, AssignmentDate) VALUES (@ColonistID, @JobID, @AssignmentDate)";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@ColonistID", colonistComboBox.SelectedValue);
                        cmd.Parameters.AddWithValue("@JobID", jobComboBox.SelectedValue);
                        cmd.Parameters.AddWithValue("@AssignmentDate", assignmentDatePicker.Value);
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Colonist assigned to job successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadAssignments();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
