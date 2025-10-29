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
    public partial class DependentForm : Form
    {
        private int selectedDependentID = -1;
        public DependentForm()
        {
            InitializeComponent();
            LoadColonists();
            InitializeGenderComboBox();
            LoadDependents();
            ClearInputFields();
        }
        private void InitializeGenderComboBox()
        {
            genderComboBox.Items.Add("M");
            genderComboBox.Items.Add("F");
            genderComboBox.Items.Add("O");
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
        private void LoadDependents()
        {
            using (SqlConnection conn = DatabaseConnection.GetConnection())
            {
                conn.Open();
                using (SqlDataAdapter adapter = new SqlDataAdapter(@"
                    SELECT d.DependentID, d.Name + ' (' + c.FirstName + ' ' + c.Surname + ')' AS FullName 
                    FROM Dependent d 
                    INNER JOIN Colonist c ON d.ColonistID = c.ColonistID", conn))
                {
                    DataTable dependentTable = new DataTable();
                    adapter.Fill(dependentTable);
                    dependentListBox.DataSource = dependentTable;
                    dependentListBox.DisplayMember = "FullName";
                    dependentListBox.ValueMember = "DependentID";
                }
            }
        }
        private bool ValidateInput()
        {
            if (colonistComboBox.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a colonist.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (string.IsNullOrWhiteSpace(nameTextBox.Text))
            {
                MessageBox.Show("Please enter a name for the dependent.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (genderComboBox.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a gender.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (string.IsNullOrWhiteSpace(relationshipTextBox.Text))
            {
                MessageBox.Show("Please enter the relationship.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                    string query = @"INSERT INTO Dependent (ColonistID, Name, DOB, Gender, Relationship) 
                                     VALUES (@ColonistID, @Name, @DOB, @Gender, @Relationship)";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@ColonistID", colonistComboBox.SelectedValue);
                        cmd.Parameters.AddWithValue("@Name", nameTextBox.Text);
                        cmd.Parameters.AddWithValue("@DOB", dobDateTimePicker.Value);
                        cmd.Parameters.AddWithValue("@Gender", genderComboBox.SelectedItem.ToString());
                        cmd.Parameters.AddWithValue("@Relationship", relationshipTextBox.Text);

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Dependent added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearInputFields();
                LoadDependents();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void ClearInputFields()
        {
            colonistComboBox.SelectedIndex = -1;
            nameTextBox.Clear();
            dobDateTimePicker.Value = DateTime.Now;
            genderComboBox.SelectedIndex = -1;
            relationshipTextBox.Clear();
        }

        private void dependentListBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (dependentListBox.SelectedIndex != -1)
            {
                DataRowView selectedRow = (DataRowView)dependentListBox.SelectedItem;
                selectedDependentID = Convert.ToInt32(selectedRow["DependentID"]);
                LoadDependentDetails(selectedDependentID);
            }
        }
        private void LoadDependentDetails(int dependentID)
        {
            using (SqlConnection conn = DatabaseConnection.GetConnection())
            {
                conn.Open();
                string query = "SELECT * FROM Dependent WHERE DependentID = @DependentID";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@DependentID", dependentID);
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            colonistComboBox.SelectedValue = reader["ColonistID"];
                            nameTextBox.Text = reader["Name"].ToString();
                            dobDateTimePicker.Value = Convert.ToDateTime(reader["DOB"]);
                            genderComboBox.SelectedItem = reader["Gender"].ToString();
                            relationshipTextBox.Text = reader["Relationship"].ToString();
                        }
                    }
                }
            }
        }

        private void UpdateButt_Click(object sender, EventArgs e)
        {
            if (selectedDependentID == -1)
            {
                MessageBox.Show("Please select a dependent to update.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                    string query = @"UPDATE Dependent 
                                     SET ColonistID = @ColonistID, Name = @Name, DOB = @DOB, 
                                         Gender = @Gender, Relationship = @Relationship
                                     WHERE DependentID = @DependentID";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@DependentID", selectedDependentID);
                        cmd.Parameters.AddWithValue("@ColonistID", colonistComboBox.SelectedValue);
                        cmd.Parameters.AddWithValue("@Name", nameTextBox.Text);
                        cmd.Parameters.AddWithValue("@DOB", dobDateTimePicker.Value);
                        cmd.Parameters.AddWithValue("@Gender", genderComboBox.SelectedItem.ToString());
                        cmd.Parameters.AddWithValue("@Relationship", relationshipTextBox.Text);

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Dependent updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearInputFields();
                LoadDependents();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DeleteButt_Click(object sender, EventArgs e)
        {
            if (selectedDependentID == -1)
            {
                MessageBox.Show("Please select a dependent to delete.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (MessageBox.Show("Are you sure you want to delete this dependent?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                try
                {
                    using (SqlConnection conn = DatabaseConnection.GetConnection())
                    {
                        conn.Open();
                        string query = "DELETE FROM Dependent WHERE DependentID = @DependentID";
                        using (SqlCommand cmd = new SqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@DependentID", selectedDependentID);
                            cmd.ExecuteNonQuery();
                        }
                    }

                    MessageBox.Show("Dependent deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearInputFields();
                    LoadDependents();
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

