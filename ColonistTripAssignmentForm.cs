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
    public partial class ColonistTripAssignmentForm : Form
    {
        public ColonistTripAssignmentForm()
        {
            InitializeComponent();
            LoadColonists();
            LoadTrips();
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
        private void LoadAssignments()
        {
            using (SqlConnection conn = DatabaseConnection.GetConnection())
            {
                conn.Open();
                string query = @"
                SELECT 
                    c.FirstName + ' ' + c.Surname AS ColonistName,
                    t.JetCode,
                    t.LaunchDate,
                    t.ReturnDate
                FROM Colonist_Trip ct
                JOIN Colonist c ON ct.ColonistID = c.ColonistID
                JOIN Trip t ON ct.TripID = t.TripID
                ORDER BY t.LaunchDate";

                using (SqlDataAdapter adapter = new SqlDataAdapter(query, conn))
                {
                    DataTable assignmentTable = new DataTable();
                    adapter.Fill(assignmentTable);
                    assignmentDataGridView.DataSource = assignmentTable;
                    assignmentDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                }
            }
        }
        private void LoadTrips()
        {
            using (SqlConnection conn = DatabaseConnection.GetConnection())
            {
                conn.Open();
                using (SqlDataAdapter adapter = new SqlDataAdapter("SELECT TripID, JetCode + ' - ' + CONVERT(varchar, LaunchDate, 103) AS TripInfo FROM Trip", conn))
                {
                    DataTable tripTable = new DataTable();
                    adapter.Fill(tripTable);
                    tripComboBox.DataSource = tripTable;
                    tripComboBox.DisplayMember = "TripInfo";
                    tripComboBox.ValueMember = "TripID";
                }
            }
        }

        private void assignButton_Click(object sender, EventArgs e)
        {
            if (colonistComboBox.SelectedIndex == -1 || tripComboBox.SelectedIndex == -1)
            {
                MessageBox.Show("Please select both a colonist and a trip.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                using (SqlConnection conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    string query = "INSERT INTO Colonist_Trip (ColonistID, TripID) VALUES (@ColonistID, @TripID)";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@ColonistID", colonistComboBox.SelectedValue);
                        cmd.Parameters.AddWithValue("@TripID", tripComboBox.SelectedValue);
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Colonist assigned to trip successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadAssignments();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
