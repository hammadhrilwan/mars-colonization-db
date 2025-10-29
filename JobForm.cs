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
    public partial class JobForm : Form
    {
        private int selectedJobID = -1;
        public JobForm()
        {
            InitializeComponent();
            LoadJobs();
            ClearInputFields();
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
                    jobListBox.DataSource = jobTable;
                    jobListBox.DisplayMember = "JobName";
                    jobListBox.ValueMember = "JobID";
                }
            }
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(jobNameTextBox.Text))
            {
                MessageBox.Show("Please enter a job name.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            return true;
        }
        private void AddButt_Click(object sender, EventArgs e)
        {
            if (!ValidateInput())
            {
                return;
            }

            try
            {
                using (SqlConnection conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    string query = @"INSERT INTO Job (JobName, Description) 
                                     VALUES (@JobName, @Description)";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@JobName", jobNameTextBox.Text);
                        cmd.Parameters.AddWithValue("@Description", descriptionTextBox.Text);

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Job added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearInputFields();
                LoadJobs();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void ClearInputFields()
        {
            jobNameTextBox.Clear();
            descriptionTextBox.Clear();
            selectedJobID = -1;
        }
        private void jobListBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (jobListBox.SelectedIndex != -1)
            {
                DataRowView selectedRow = (DataRowView)jobListBox.SelectedItem;
                selectedJobID = Convert.ToInt32(selectedRow["JobID"]);
                LoadJobDetails(selectedJobID);
            }
        }
        private void LoadJobDetails(int jobID)
        {
            using (SqlConnection conn = DatabaseConnection.GetConnection())
            {
                conn.Open();
                string query = "SELECT * FROM Job WHERE JobID = @JobID";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@JobID", jobID);
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            jobNameTextBox.Text = reader["JobName"].ToString();
                            descriptionTextBox.Text = reader["Description"].ToString();
                        }
                    }
                }
            }
        }

        private void UpdateButt_Click(object sender, EventArgs e)
        {
            if (selectedJobID == -1)
            {
                MessageBox.Show("Please select a job to update.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!ValidateInput())
            {
                return;
            }

            try
            {
                using (SqlConnection conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    string query = @"UPDATE Job 
                                     SET JobName = @JobName, Description = @Description
                                     WHERE JobID = @JobID";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@JobID", selectedJobID);
                        cmd.Parameters.AddWithValue("@JobName", jobNameTextBox.Text);
                        cmd.Parameters.AddWithValue("@Description", descriptionTextBox.Text);

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Job updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearInputFields();
                LoadJobs();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DeleteButt_Click(object sender, EventArgs e)
        {
            if (selectedJobID == -1)
            {
                MessageBox.Show("Please select a job to delete.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (MessageBox.Show("Are you sure you want to delete this job?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                try
                {
                    using (SqlConnection conn = DatabaseConnection.GetConnection())
                    {
                        conn.Open();
                        string query = "DELETE FROM Job WHERE JobID = @JobID";
                        using (SqlCommand cmd = new SqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@JobID", selectedJobID);
                            cmd.ExecuteNonQuery();
                        }
                    }

                    MessageBox.Show("Job deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearInputFields();
                    LoadJobs();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void clrButt_Click(object sender, EventArgs e)
        {
            ClearInputFields();
        }
    }
}
