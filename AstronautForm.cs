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
    public partial class AstronautForm : Form
    {
        private int selectedAstronautID = -1;
        public AstronautForm()
        {
            InitializeComponent();
            LoadAstronauts();
            ClearInputFields();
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
                    astronautListBox.DataSource = astronautTable;
                    astronautListBox.DisplayMember = "Name";
                    astronautListBox.ValueMember = "AstronautID";
                }
            }
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(nameTextBox.Text))
            {
                MessageBox.Show("Please enter a name.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (string.IsNullOrWhiteSpace(qualificationTextBox.Text))
            {
                MessageBox.Show("Please enter a qualification.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (string.IsNullOrWhiteSpace(rankTextBox.Text))
            {
                MessageBox.Show("Please enter a rank.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (spaceHoursNumericUpDown.Value < 0)
            {
                MessageBox.Show("Space hours cannot be negative.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                    string query = @"INSERT INTO Astronaut (Name, Qualification, Rank, SpaceHours) 
                                     VALUES (@Name, @Qualification, @Rank, @SpaceHours)";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Name", nameTextBox.Text);
                        cmd.Parameters.AddWithValue("@Qualification", qualificationTextBox.Text);
                        cmd.Parameters.AddWithValue("@Rank", rankTextBox.Text);
                        cmd.Parameters.AddWithValue("@SpaceHours", spaceHoursNumericUpDown.Value);

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Astronaut added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearInputFields();
                LoadAstronauts();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void ClearInputFields()
        {
            nameTextBox.Clear();
            qualificationTextBox.Clear();
            rankTextBox.Clear();
            spaceHoursNumericUpDown.Value = 0;
        }
        private void astronautListBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (astronautListBox.SelectedIndex != -1)
            {
                DataRowView selectedRow = (DataRowView)astronautListBox.SelectedItem;
                selectedAstronautID = Convert.ToInt32(selectedRow["AstronautID"]);
                LoadAstronautDetails(selectedAstronautID);
            }
        }
        private void LoadAstronautDetails(int astronautID)
        {
            using (SqlConnection conn = DatabaseConnection.GetConnection())
            {
                conn.Open();
                string query = "SELECT * FROM Astronaut WHERE AstronautID = @AstronautID";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@AstronautID", astronautID);
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            nameTextBox.Text = reader["Name"].ToString();
                            qualificationTextBox.Text = reader["Qualification"].ToString();
                            rankTextBox.Text = reader["Rank"].ToString();
                            spaceHoursNumericUpDown.Value = Convert.ToDecimal(reader["SpaceHours"]);
                        }
                    }
                }
            }
        }

        private void UpdateButt_Click(object sender, EventArgs e)
        {
            if (selectedAstronautID == -1)
            {
                MessageBox.Show("Please select an astronaut to update.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                    string query = @"UPDATE Astronaut 
                                     SET Name = @Name, Qualification = @Qualification, Rank = @Rank, SpaceHours = @SpaceHours
                                     WHERE AstronautID = @AstronautID";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@AstronautID", selectedAstronautID);
                        cmd.Parameters.AddWithValue("@Name", nameTextBox.Text);
                        cmd.Parameters.AddWithValue("@Qualification", qualificationTextBox.Text);
                        cmd.Parameters.AddWithValue("@Rank", rankTextBox.Text);
                        cmd.Parameters.AddWithValue("@SpaceHours", spaceHoursNumericUpDown.Value);

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Astronaut updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearInputFields();
                LoadAstronauts();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DeleteButt_Click(object sender, EventArgs e)
        {
            if (selectedAstronautID == -1)
            {
                MessageBox.Show("Please select an astronaut to delete.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (MessageBox.Show("Are you sure you want to delete this astronaut?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                try
                {
                    using (SqlConnection conn = DatabaseConnection.GetConnection())
                    {
                        conn.Open();
                        string query = "DELETE FROM Astronaut WHERE AstronautID = @AstronautID";
                        using (SqlCommand cmd = new SqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@AstronautID", selectedAstronautID);
                            cmd.ExecuteNonQuery();
                        }
                    }

                    MessageBox.Show("Astronaut deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearInputFields();
                    LoadAstronauts();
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
