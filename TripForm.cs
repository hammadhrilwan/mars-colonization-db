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
    public partial class TripForm : Form
    {
        private int selectedTripID = -1;

        public TripForm()
        {
            InitializeComponent();
            LoadEJets();
            LoadTrips();
            ClearInputFields();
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
        private void LoadTrips()
        {
            using (SqlConnection conn = DatabaseConnection.GetConnection())
            {
                conn.Open();
                using (SqlDataAdapter adapter = new SqlDataAdapter(@"
                    SELECT TripID, JetCode + ' - ' + CONVERT(varchar, LaunchDate, 103) AS TripInfo 
                    FROM Trip", conn))
                {
                    DataTable tripTable = new DataTable();
                    adapter.Fill(tripTable);
                    tripListBox.DataSource = tripTable;
                    tripListBox.DisplayMember = "TripInfo";
                    tripListBox.ValueMember = "TripID";
                }
            }
        }

        private bool ValidateInput()
        {
            if (eJetComboBox.SelectedIndex == -1)
            {
                MessageBox.Show("Please select an E-Jet.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (departureDateTimePicker.Value >= arrivalDateTimePicker.Value)
            {
                MessageBox.Show("Arrival date must be after departure date.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                    string query = @"INSERT INTO Trip (JetCode, LaunchDate, ReturnDate) 
                                     VALUES (@JetCode, @DepartureDate, @ArrivalDate)";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@JetCode", eJetComboBox.SelectedValue);
                        cmd.Parameters.AddWithValue("@DepartureDate", departureDateTimePicker.Value);
                        cmd.Parameters.AddWithValue("@ArrivalDate", arrivalDateTimePicker.Value);

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Trip added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearInputFields();
                LoadTrips();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void ClearInputFields()
        {
            eJetComboBox.SelectedIndex = -1;
            departureDateTimePicker.Value = DateTime.Now;
            arrivalDateTimePicker.Value = DateTime.Now.AddDays(1);
        }

        private void tripListBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tripListBox.SelectedIndex != -1)
            {
                DataRowView selectedRow = (DataRowView)tripListBox.SelectedItem;
                selectedTripID = Convert.ToInt32(selectedRow["TripID"]);
                LoadTripDetails(selectedTripID);
            }

        }
        private void LoadTripDetails(int tripID)
        {
            using (SqlConnection conn = DatabaseConnection.GetConnection())
            {
                conn.Open();
                string query = "SELECT * FROM Trip WHERE TripID = @TripID";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@TripID", tripID);
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            eJetComboBox.SelectedValue = reader["JetCode"].ToString();
                            departureDateTimePicker.Value = Convert.ToDateTime(reader["LaunchDate"]);
                            arrivalDateTimePicker.Value = Convert.ToDateTime(reader["ReturnDate"]);
                        }
                    }
                }
            }
        }

        private void UpdateButt_Click(object sender, EventArgs e)
        {
            if (selectedTripID == -1)
            {
                MessageBox.Show("Please select a trip to update.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                    string query = @"UPDATE Trip 
                                     SET JetCode = @JetCode, LaunchDate = @DepartureDate, ReturnDate = @ArrivalDate
                                     WHERE TripID = @TripID";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@TripID", selectedTripID);
                        cmd.Parameters.AddWithValue("@JetCode", eJetComboBox.SelectedValue);
                        cmd.Parameters.AddWithValue("@DepartureDate", departureDateTimePicker.Value);
                        cmd.Parameters.AddWithValue("@ArrivalDate", arrivalDateTimePicker.Value);

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Trip updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearInputFields();
                LoadTrips();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DeleteButt_Click(object sender, EventArgs e)
        {
            if (selectedTripID == -1)
            {
                MessageBox.Show("Please select a trip to delete.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (MessageBox.Show("Are you sure you want to delete this trip?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                try
                {
                    using (SqlConnection conn = DatabaseConnection.GetConnection())
                    {
                        conn.Open();
                        string query = "DELETE FROM Trip WHERE TripID = @TripID";
                        using (SqlCommand cmd = new SqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@TripID", selectedTripID);
                            cmd.ExecuteNonQuery();
                        }
                    }

                    MessageBox.Show("Trip deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearInputFields();
                    LoadTrips();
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
