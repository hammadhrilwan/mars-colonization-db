using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MarsColonization
{
    public partial class ReportsForm : Form
    {
        public ReportsForm()
        {
            InitializeComponent();
            InitializeReportComboBox();
        }
        private void InitializeReportComboBox()
        {
            reportComboBox.Items.AddRange(new string[] {
            "Colonists with Dependents",
            "Astronauts and Their Assigned E-Jets",
            "Colonists, Their Houses, and Jobs",
            "Trip Details with Colonists",
            "E-Jet Usage Statistics"
        });
            reportComboBox.SelectedIndex = 0;
        }
        private void loadReportButton_Click(object sender, EventArgs e)
        {
            string selectedReport = reportComboBox.SelectedItem.ToString();
            switch (selectedReport)
            {
                case "Colonists with Dependents":
                    LoadColonistsWithDependents();
                    break;
                case "Astronauts and Their Assigned E-Jets":
                    LoadAstronautsWithEJets();
                    break;
                case "Colonists, Their Houses, and Jobs":
                    LoadColonistsHousesAndJobs();
                    break;
                case "Trip Details with Colonists":
                    LoadTripDetailsWithColonists();
                    break;
                case "E-Jet Usage Statistics":
                    LoadEJetUsageStatistics();
                    break;
            }
        }
        private void LoadColonistsWithDependents()
        {
            string query = @"
            SELECT c.FirstName + ' ' + c.Surname AS ColonistName, 
                   c.Age, c.Gender, c.Qualification,
                   d.Name AS DependentName, d.Age AS DependentAge, 
                   d.Gender AS DependentGender, d.Relationship
            FROM Colonist c
            LEFT JOIN Dependent d ON c.ColonistID = d.ColonistID
            ORDER BY c.Surname, c.FirstName, d.Name";

            LoadReport(query);
        }

        private void LoadAstronautsWithEJets()
        {
            string query = @"
            SELECT a.Name AS AstronautName, a.Rank, a.SpaceHours,
                   e.JetCode, e.JetType, e.PassengerSeats
            FROM Astronaut a
            LEFT JOIN Astronaut_E_Jet ae ON a.AstronautID = ae.AstronautID
            LEFT JOIN E_Jet e ON ae.JetCode = e.JetCode
            ORDER BY a.Name, e.JetCode";

            LoadReport(query);
        }

        private void LoadColonistsHousesAndJobs()
        {
            string query = @"
            SELECT c.FirstName + ' ' + c.Surname AS ColonistName,
                   h.LotNumber, h.NumberOfRooms, 
                   j.JobName, cj.AssignmentDate AS JobAssignmentDate
            FROM Colonist c
            LEFT JOIN Colonist_House ch ON c.ColonistID = ch.ColonistID
            LEFT JOIN House h ON ch.LotNumber = h.LotNumber
            LEFT JOIN Colonist_Job cj ON c.ColonistID = cj.ColonistID
            LEFT JOIN Job j ON cj.JobID = j.JobID
            ORDER BY c.Surname, c.FirstName, cj.AssignmentDate DESC";

            LoadReport(query);
        }
        private void LoadTripDetailsWithColonists()
        {
            string query = @"
            SELECT t.TripID, t.LaunchDate, t.ReturnDate, 
                   e.JetCode, e.JetType,
                   COUNT(ct.ColonistID) AS NumberOfColonists,
                   STRING_AGG(c.FirstName + ' ' + c.Surname, ', ') AS Colonists
            FROM Trip t
            JOIN E_Jet e ON t.JetCode = e.JetCode
            LEFT JOIN Colonist_Trip ct ON t.TripID = ct.TripID
            LEFT JOIN Colonist c ON ct.ColonistID = c.ColonistID
            GROUP BY t.TripID, t.LaunchDate, t.ReturnDate, e.JetCode, e.JetType
            ORDER BY t.LaunchDate DESC";

            LoadReport(query);
        }

        private void LoadEJetUsageStatistics()
        {
            string query = @"
            SELECT e.JetCode, e.JetType, e.PassengerSeats,
                   COUNT(DISTINCT t.TripID) AS NumberOfTrips,
                   COUNT(DISTINCT ct.ColonistID) AS TotalColonistsTransported,
                   AVG(DATEDIFF(day, t.LaunchDate, t.ReturnDate)) AS AverageTripDuration
            FROM E_Jet e
            LEFT JOIN Trip t ON e.JetCode = t.JetCode
            LEFT JOIN Colonist_Trip ct ON t.TripID = ct.TripID
            GROUP BY e.JetCode, e.JetType, e.PassengerSeats
            ORDER BY NumberOfTrips DESC";

            LoadReport(query);
        }
        private void LoadReport(string query)
        {
            using (SqlConnection conn = DatabaseConnection.GetConnection())
            {
                conn.Open();
                using (SqlDataAdapter adapter = new SqlDataAdapter(query, conn))
                {
                    DataTable reportTable = new DataTable();
                    adapter.Fill(reportTable);
                    reportDataGridView.DataSource = reportTable;
                }
            }
        }

        private void exportButton_Click(object sender, EventArgs e)
        {
            if (reportDataGridView.DataSource != null)
            {
                SaveFileDialog sfd = new SaveFileDialog();
                sfd.Filter = "CSV (*.csv)|*.csv";
                sfd.FileName = "Output.csv";
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    using (StreamWriter sw = new StreamWriter(sfd.FileName))
                    {
                        // Write headers
                        for (int i = 0; i < reportDataGridView.Columns.Count; i++)
                        {
                            sw.Write(reportDataGridView.Columns[i].HeaderText);
                            if (i < reportDataGridView.Columns.Count - 1)
                                sw.Write(",");
                        }
                        sw.WriteLine();

                        // Write data
                        foreach (DataGridViewRow row in reportDataGridView.Rows)
                        {
                            for (int i = 0; i < reportDataGridView.Columns.Count; i++)
                            {
                                sw.Write(row.Cells[i].Value);
                                if (i < reportDataGridView.Columns.Count - 1)
                                    sw.Write(",");
                            }
                            sw.WriteLine();
                        }
                    }
                    MessageBox.Show("Data exported successfully!", "Export", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }
    }
}
