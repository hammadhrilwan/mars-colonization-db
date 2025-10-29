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
    public partial class ColonistForm : Form
    {
        private int selectedColonistID = -1;
        public ColonistForm()
        {
            InitializeComponent();
            InitializeGenderComboBox();
            LoadColonists();
            ClearInputFields();
        }
        private void InitializeGenderComboBox()
        {
            genderComboBox.Items.Add("M");
            genderComboBox.Items.Add("F");
            genderComboBox.Items.Add("O");
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(mcidTextBox.Text))
            {
                MessageBox.Show("Please enter a valid MarsColonization ID.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (string.IsNullOrWhiteSpace(firstNameTextBox.Text))
            {
                MessageBox.Show("Please enter a first name.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (string.IsNullOrWhiteSpace(surnameTextBox.Text))
            {
                MessageBox.Show("Please enter a surname.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (genderComboBox.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a gender.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (!int.TryParse(familyMembersCountNumericUpDown.Text, out int familyMembersCount) || familyMembersCount < 0)
            {
                MessageBox.Show("Please enter a valid number of family members.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            return true;
        }
        private void LoadColonists()
        {
            using (SqlConnection conn = DatabaseConnection.GetConnection())
            {
                conn.Open();
                using (SqlDataAdapter adapter = new SqlDataAdapter("SELECT ColonistID, MarsColonizationID FROM Colonist", conn))
                {
                    DataTable colonistTable = new DataTable();
                    adapter.Fill(colonistTable);
                    colonistListBox.DataSource = colonistTable;
                    colonistListBox.DisplayMember = "MarsColonizationID";
                    colonistListBox.ValueMember = "ColonistID";
                }
            }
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
                    string query = @"INSERT INTO Colonist (MarsColonizationID, FirstName, MiddleName, Surname, DOB, Qualification, 
                                 EarthAddress, Gender, ContactNo, CivilStatus, FamilyMembersCount) 
                                 VALUES (@MarsColonizationID, @FirstName, @MiddleName, @Surname, @DOB, @Qualification, 
                                 @EarthAddress, @Gender, @ContactNo, @CivilStatus, @FamilyMembersCount)";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@MarsColonizationID", mcidTextBox.Text);
                        cmd.Parameters.AddWithValue("@FirstName", firstNameTextBox.Text);
                        cmd.Parameters.AddWithValue("@MiddleName", middleNameTextBox.Text);
                        cmd.Parameters.AddWithValue("@Surname", surnameTextBox.Text);
                        cmd.Parameters.AddWithValue("@DOB", dobDateTimePicker.Value);
                        cmd.Parameters.AddWithValue("@Qualification", qualificationTextBox.Text);
                        cmd.Parameters.AddWithValue("@EarthAddress", earthAddressTextBox.Text);
                        cmd.Parameters.AddWithValue("@Gender", genderComboBox.SelectedItem.ToString());
                        cmd.Parameters.AddWithValue("@ContactNo", contactNoTextBox.Text);
                        cmd.Parameters.AddWithValue("@CivilStatus", civilStatusTextBox.Text);
                        cmd.Parameters.AddWithValue("@FamilyMembersCount", familyMembersCountNumericUpDown.Value);

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Colonist added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearInputFields();
                LoadColonists();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void ClearInputFields()
        {
            mcidTextBox.Clear();
            firstNameTextBox.Clear();
            middleNameTextBox.Clear();
            surnameTextBox.Clear();
            dobDateTimePicker.Value = DateTime.Now;
            qualificationTextBox.Clear();
            earthAddressTextBox.Clear();
            genderComboBox.SelectedIndex = -1;
            contactNoTextBox.Clear();
            civilStatusTextBox.Clear();
            familyMembersCountNumericUpDown.Value = 0;
        }
        private void LoadColonistDetails(int colonistID)
        {
            using (SqlConnection conn = DatabaseConnection.GetConnection())
            {
                conn.Open();
                string query = "SELECT * FROM Colonist WHERE ColonistID = @ColonistID";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@ColonistID", colonistID);
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            mcidTextBox.Text = reader["MarsColonizationID"].ToString();
                            firstNameTextBox.Text = reader["FirstName"].ToString();
                            middleNameTextBox.Text = reader["MiddleName"].ToString();
                            surnameTextBox.Text = reader["Surname"].ToString();
                            dobDateTimePicker.Value = Convert.ToDateTime(reader["DOB"]);
                            qualificationTextBox.Text = reader["Qualification"].ToString();
                            earthAddressTextBox.Text = reader["EarthAddress"].ToString();
                            genderComboBox.SelectedItem = reader["Gender"].ToString();
                            contactNoTextBox.Text = reader["ContactNo"].ToString();
                            civilStatusTextBox.Text = reader["CivilStatus"].ToString();
                            familyMembersCountNumericUpDown.Value = Convert.ToDecimal(reader["FamilyMembersCount"]);
                        }
                    }
                }
            }
        }
        private void ColonistForm_Load(object sender, EventArgs e)
        {

        }

        private void UpdateButt_Click(object sender, EventArgs e)
        {
            if (selectedColonistID == -1)
            {
                MessageBox.Show("Please select a colonist to update.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                    string query = @"UPDATE Colonist 
                                 SET MarsColonizationID = @MarsColonizationID, FirstName = @FirstName, MiddleName = @MiddleName, Surname = @Surname, 
                                     DOB = @DOB, Qualification = @Qualification, EarthAddress = @EarthAddress, 
                                     Gender = @Gender, ContactNo = @ContactNo, CivilStatus = @CivilStatus, 
                                     FamilyMembersCount = @FamilyMembersCount
                                 WHERE ColonistID = @ColonistID";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@ColonistID", selectedColonistID);
                        cmd.Parameters.AddWithValue("@MarsColonizationID", mcidTextBox.Text);
                        cmd.Parameters.AddWithValue("@FirstName", firstNameTextBox.Text);
                        cmd.Parameters.AddWithValue("@MiddleName", middleNameTextBox.Text);
                        cmd.Parameters.AddWithValue("@Surname", surnameTextBox.Text);
                        cmd.Parameters.AddWithValue("@DOB", dobDateTimePicker.Value);
                        cmd.Parameters.AddWithValue("@Qualification", qualificationTextBox.Text);
                        cmd.Parameters.AddWithValue("@EarthAddress", earthAddressTextBox.Text);
                        cmd.Parameters.AddWithValue("@Gender", genderComboBox.SelectedItem.ToString());
                        cmd.Parameters.AddWithValue("@ContactNo", contactNoTextBox.Text);
                        cmd.Parameters.AddWithValue("@CivilStatus", civilStatusTextBox.Text);
                        cmd.Parameters.AddWithValue("@FamilyMembersCount", familyMembersCountNumericUpDown.Value);

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Colonist updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearInputFields();
                LoadColonists();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        
        }

        private void DeleteButt_Click(object sender, EventArgs e)
        {
            if (selectedColonistID == -1)
            {
                MessageBox.Show("Please select a colonist to delete.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (MessageBox.Show("Are you sure you want to delete this colonist?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                try
                {
                    using (SqlConnection conn = DatabaseConnection.GetConnection())
                    {
                        conn.Open();
                        string query = "DELETE FROM Colonist WHERE ColonistID = @ColonistID";
                        using (SqlCommand cmd = new SqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@ColonistID", selectedColonistID);
                            cmd.ExecuteNonQuery();
                        }
                    }

                    MessageBox.Show("Colonist deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearInputFields();
                    LoadColonists();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void colonistListBox_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            if (colonistListBox.SelectedIndex != -1)
            {
                DataRowView selectedRow = (DataRowView)colonistListBox.SelectedItem;
                selectedColonistID = Convert.ToInt32(selectedRow["ColonistID"]);
                LoadColonistDetails(selectedColonistID);
            }
        }

        private void clrButt_Click(object sender, EventArgs e)
        {
            ClearInputFields();
        }

    }
}
