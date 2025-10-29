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
    public partial class AstronautEJetAssignmentForm : Form
    {
        public AstronautEJetAssignmentForm()
        {
            InitializeComponent();
            LoadAstronauts();
            LoadEJets();
            LoadAssignments();
        }
        private void LoadAstronauts()
        {
            using (SqlConnection conn = DatabaseConnection.GetConnection())
            {
                conn.Open();
                using (SqlDataAdapter adapter = new SqlDataAdapter("SELECT AstronautID, Name FROM Astronaut", conn))
                {
                    DataTable astronautTable = new DataTable();
                    adapter.Fill(astronautTable);
                    astronautComboBox.DataSource = astronautTable;
                    astronautComboBox.DisplayMember = "Name";
                    astronautComboBox.ValueMember = "AstronautID";
                }
            }
        }

        private void LoadEJets()
        {
            using (SqlConnection conn = DatabaseConnection.GetConnection())
            {
                conn.Open();
                using (SqlDataAdapter adapter = new SqlDataAdapter("SELECT JetCode FROM E_Jet", conn))
                {
                    DataTable eJetTable = new DataTable();
                    adapter.Fill(eJetTable);
                    eJetComboBox.DataSource = eJetTable;
                    eJetComboBox.DisplayMember = "JetCode";
                    eJetComboBox.ValueMember = "JetCode";
                }
            }
        }

        private void LoadAssignments()
        {
            using (SqlConnection conn = DatabaseConnection.GetConnection())
            {
                conn.Open();
                string query = @"SELECT a.Name AS AstronautName, ae.JetCode 
                             FROM Astronaut_E_Jet ae
                             JOIN Astronaut a ON ae.AstronautID = a.AstronautID";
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
            if (astronautComboBox.SelectedIndex == -1 || eJetComboBox.SelectedIndex == -1)
            {
                MessageBox.Show("Please select both an astronaut and an E-Jet.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                using (SqlConnection conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    string query = "INSERT INTO Astronaut_E_Jet (AstronautID, JetCode) VALUES (@AstronautID, @JetCode)";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@AstronautID", astronautComboBox.SelectedValue);
                        cmd.Parameters.AddWithValue("@JetCode", eJetComboBox.SelectedValue);
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Astronaut assigned to E-Jet successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadAssignments();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
