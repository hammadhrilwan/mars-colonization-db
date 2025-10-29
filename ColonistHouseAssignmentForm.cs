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
    public partial class ColonistHouseAssignmentForm : Form
    {
        public ColonistHouseAssignmentForm()
        {
            InitializeComponent();
            LoadColonists();
            LoadHouses();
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

        private void LoadHouses()
        {
            using (SqlConnection conn = DatabaseConnection.GetConnection())
            {
                conn.Open();
                using (SqlDataAdapter adapter = new SqlDataAdapter("SELECT LotNumber FROM House", conn))
                {
                    DataTable houseTable = new DataTable();
                    adapter.Fill(houseTable);
                    houseComboBox.DataSource = houseTable;
                    houseComboBox.DisplayMember = "LotNumber";
                    houseComboBox.ValueMember = "LotNumber";
                }
            }
        }

        private void LoadAssignments()
        {
            using (SqlConnection conn = DatabaseConnection.GetConnection())
            {
                conn.Open();
                string query = @"SELECT c.FirstName + ' ' + c.Surname AS ColonistName, ch.LotNumber, ch.AssignmentDate 
                             FROM Colonist_House ch
                             JOIN Colonist c ON ch.ColonistID = c.ColonistID";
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
            if (colonistComboBox.SelectedIndex == -1 || houseComboBox.SelectedIndex == -1)
            {
                MessageBox.Show("Please select both a colonist and a house.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                using (SqlConnection conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    string query = "INSERT INTO Colonist_House (ColonistID, LotNumber, AssignmentDate) VALUES (@ColonistID, @LotNumber, @AssignmentDate)";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@ColonistID", colonistComboBox.SelectedValue);
                        cmd.Parameters.AddWithValue("@LotNumber", houseComboBox.SelectedValue);
                        cmd.Parameters.AddWithValue("@AssignmentDate", assignmentDatePicker.Value);
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Colonist assigned to house successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadAssignments();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
