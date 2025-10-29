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
    public partial class EJetForm : Form
    {
        private string selectedJetCode = null;
        public EJetForm()
        {
            InitializeComponent();
            LoadEJets();
        }
        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(jetCodeTextBox.Text))
            {
                MessageBox.Show("Please enter a Jet Code.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (passengerSeatsNumericUpDown.Value <= 0)
            {
                MessageBox.Show("Number of passenger seats must be greater than 0.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (string.IsNullOrWhiteSpace(nepTextBox.Text))
            {
                MessageBox.Show("Please enter a Nuclear Engine Power.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (!int.TryParse(MYtextBox.Text, out int madeYear) || madeYear <= 2000)
            {
                MessageBox.Show("Please enter a valid Made Year (after 2000).", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (string.IsNullOrWhiteSpace(weightTextBox.Text))
            {
                MessageBox.Show("Please enter a Weight.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (string.IsNullOrWhiteSpace(powerSourceTextBox.Text))
            {
                MessageBox.Show("Please enter a Power Source.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (string.IsNullOrWhiteSpace(jetTypeTextBox.Text))
            {
                MessageBox.Show("Please enter a Jet Type.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            return true;
        }
        private void LoadEJets()
        {
            using (SqlConnection conn = DatabaseConnection.GetConnection())
            {
                conn.Open();
                using (SqlDataAdapter adapter = new SqlDataAdapter("SELECT JetCode, JetCode + ' - ' + JetType AS JetInfo FROM E_Jet", conn))
                {
                    DataTable eJetTable = new DataTable();
                    adapter.Fill(eJetTable);
                    eJetListBox.DataSource = eJetTable;
                    eJetListBox.DisplayMember = "JetInfo";
                    eJetListBox.ValueMember = "JetCode";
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
                    string query = @"INSERT INTO E_Jet (JetCode, PassengerSeats, NuclearEnginePower, MadeYear, Weight, PowerSource, JetType) 
                                     VALUES (@JetCode, @PassengerSeats, @NuclearEnginePower, @MadeYear, @Weight, @PowerSource, @JetType)";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@JetCode", jetCodeTextBox.Text);
                        cmd.Parameters.AddWithValue("@PassengerSeats", passengerSeatsNumericUpDown.Value);
                        cmd.Parameters.AddWithValue("@NuclearEnginePower", nepTextBox.Text);
                        cmd.Parameters.AddWithValue("@MadeYear", int.Parse(MYtextBox.Text));
                        cmd.Parameters.AddWithValue("@Weight", weightTextBox.Text);
                        cmd.Parameters.AddWithValue("@PowerSource", powerSourceTextBox.Text);
                        cmd.Parameters.AddWithValue("@JetType", jetTypeTextBox.Text);

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("E-Jet added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearInputFields();
                LoadEJets();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void ClearInputFields()
        {
            jetCodeTextBox.Clear();
            passengerSeatsNumericUpDown.Value = 0;
            nepTextBox.Clear();
            MYtextBox.Clear();
            weightTextBox.Clear();
            powerSourceTextBox.Clear();
            jetTypeTextBox.Clear();
        }

        private void eJetListBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (eJetListBox.SelectedIndex != -1)
            {
                DataRowView selectedRow = (DataRowView)eJetListBox.SelectedItem;
                selectedJetCode = selectedRow["JetCode"].ToString();
                LoadEJetDetails(selectedJetCode);
            }
        }
        private void LoadEJetDetails(string jetCode)
        {
            using (SqlConnection conn = DatabaseConnection.GetConnection())
            {
                conn.Open();
                string query = "SELECT * FROM E_Jet WHERE JetCode = @JetCode";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@JetCode", jetCode);
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            jetCodeTextBox.Text = reader["JetCode"].ToString();
                            passengerSeatsNumericUpDown.Value = Convert.ToDecimal(reader["PassengerSeats"]);
                            nepTextBox.Text = reader["NuclearEnginePower"].ToString();
                            MYtextBox.Text = reader["MadeYear"].ToString();
                            weightTextBox.Text = reader["Weight"].ToString();
                            powerSourceTextBox.Text = reader["PowerSource"].ToString();
                            jetTypeTextBox.Text = reader["JetType"].ToString();
                        }
                    }
                }
            }
        }

        private void UpdateButt_Click(object sender, EventArgs e)
        {
            if (selectedJetCode == null)
            {
                MessageBox.Show("Please select an E-Jet to update.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                    string query = @"UPDATE E_Jet 
                                     SET PassengerSeats = @PassengerSeats, NuclearEnginePower = @NuclearEnginePower, 
                                         MadeYear = @MadeYear, Weight = @Weight, PowerSource = @PowerSource, JetType = @JetType
                                     WHERE JetCode = @JetCode";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@JetCode", selectedJetCode);
                        cmd.Parameters.AddWithValue("@PassengerSeats", passengerSeatsNumericUpDown.Value);
                        cmd.Parameters.AddWithValue("@NuclearEnginePower", nepTextBox.Text);
                        cmd.Parameters.AddWithValue("@MadeYear", int.Parse(MYtextBox.Text));
                        cmd.Parameters.AddWithValue("@Weight", weightTextBox.Text);
                        cmd.Parameters.AddWithValue("@PowerSource", powerSourceTextBox.Text);
                        cmd.Parameters.AddWithValue("@JetType", jetTypeTextBox.Text);

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("E-Jet updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearInputFields();
                LoadEJets();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DeleteButt_Click(object sender, EventArgs e)
        {
            if (selectedJetCode == null)
            {
                MessageBox.Show("Please select an E-Jet to delete.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (MessageBox.Show("Are you sure you want to delete this E-Jet?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                try
                {
                    using (SqlConnection conn = DatabaseConnection.GetConnection())
                    {
                        conn.Open();
                        string query = "DELETE FROM E_Jet WHERE JetCode = @JetCode";
                        using (SqlCommand cmd = new SqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@JetCode", selectedJetCode);
                            cmd.ExecuteNonQuery();
                        }
                    }

                    MessageBox.Show("E-Jet deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearInputFields();
                    LoadEJets();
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
