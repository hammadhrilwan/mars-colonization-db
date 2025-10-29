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
    public partial class HouseForm : Form
    {
        private string selectedLotNumber = null;
        public HouseForm()
        {
            InitializeComponent();
            LoadHouses();
            ClearInputFields();
        }
        private void LoadHouses()
        {
            using (SqlConnection conn = DatabaseConnection.GetConnection())
            {
                conn.Open();
                using (SqlDataAdapter adapter = new SqlDataAdapter("SELECT LotNumber, NumberOfRooms, SquareFeet FROM House", conn))
                {
                    DataTable houseTable = new DataTable();
                    adapter.Fill(houseTable);
                    houseListBox.DataSource = houseTable;
                    houseListBox.DisplayMember = "LotNumber";
                    houseListBox.ValueMember = "LotNumber";
                }
            }
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(lotNumberTextBox.Text))
            {
                MessageBox.Show("Please enter a lot number.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (numberOfRoomsNumericUpDown.Value <= 0)
            {
                MessageBox.Show("Number of rooms must be greater than 0.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (squareFeetNumericUpDown.Value <= 0)
            {
                MessageBox.Show("Square feet must be greater than 0.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                    string query = @"INSERT INTO House (LotNumber, NumberOfRooms, SquareFeet) 
                                     VALUES (@LotNumber, @NumberOfRooms, @SquareFeet)";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@LotNumber", lotNumberTextBox.Text);
                        cmd.Parameters.AddWithValue("@NumberOfRooms", numberOfRoomsNumericUpDown.Value);
                        cmd.Parameters.AddWithValue("@SquareFeet", squareFeetNumericUpDown.Value);

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("House added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearInputFields();
                LoadHouses();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void ClearInputFields()
        {
            lotNumberTextBox.Clear();
            numberOfRoomsNumericUpDown.Value = 1;
            squareFeetNumericUpDown.Value = 0;
            selectedLotNumber = null;
        }
        private void houseListBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (houseListBox.SelectedIndex != -1)
            {
                DataRowView selectedRow = (DataRowView)houseListBox.SelectedItem;
                selectedLotNumber = selectedRow["LotNumber"].ToString();
                LoadHouseDetails(selectedLotNumber);
            }
        }
        private void LoadHouseDetails(string lotNumber)
        {
            using (SqlConnection conn = DatabaseConnection.GetConnection())
            {
                conn.Open();
                string query = "SELECT * FROM House WHERE LotNumber = @LotNumber";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@LotNumber", lotNumber);
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            lotNumberTextBox.Text = reader["LotNumber"].ToString();
                            numberOfRoomsNumericUpDown.Value = Convert.ToInt32(reader["NumberOfRooms"]);
                            squareFeetNumericUpDown.Value = Convert.ToDecimal(reader["SquareFeet"]);
                        }
                    }
                }
            }
        }

        private void UpdateButt_Click(object sender, EventArgs e)
        {
            if (selectedLotNumber == null)
            {
                MessageBox.Show("Please select a house to update.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                    string query = @"UPDATE House 
                                     SET NumberOfRooms = @NumberOfRooms, SquareFeet = @SquareFeet
                                     WHERE LotNumber = @LotNumber";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@LotNumber", selectedLotNumber);
                        cmd.Parameters.AddWithValue("@NumberOfRooms", numberOfRoomsNumericUpDown.Value);
                        cmd.Parameters.AddWithValue("@SquareFeet", squareFeetNumericUpDown.Value);

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("House updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearInputFields();
                LoadHouses();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DeleteButt_Click(object sender, EventArgs e)
        {
            if (selectedLotNumber == null)
            {
                MessageBox.Show("Please select a house to delete.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (MessageBox.Show("Are you sure you want to delete this house?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                try
                {
                    using (SqlConnection conn = DatabaseConnection.GetConnection())
                    {
                        conn.Open();
                        string query = "DELETE FROM House WHERE LotNumber = @LotNumber";
                        using (SqlCommand cmd = new SqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@LotNumber", selectedLotNumber);
                            cmd.ExecuteNonQuery();
                        }
                    }

                    MessageBox.Show("House deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearInputFields();
                    LoadHouses();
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
