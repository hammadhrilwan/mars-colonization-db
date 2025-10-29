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
using System.Windows.Forms.DataVisualization.Charting;

namespace MarsColonization
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
          

        }
       

        private void colonistToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ColonistForm colonistForm = new ColonistForm();
            colonistForm.ShowDialog();
        }

        private void dependentToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DependentForm dependentForm = new DependentForm();
            dependentForm.ShowDialog();
        }

        private void eJetToolStripMenuItem_Click(object sender, EventArgs e)
        {
            EJetForm eJetForm = new EJetForm();
            eJetForm.ShowDialog();
        }

        private void astronautToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AstronautForm astronautForm = new AstronautForm();
            astronautForm.ShowDialog();
        }

        private void tripToolStripMenuItem_Click(object sender, EventArgs e)
        {
            TripForm tripForm = new TripForm();
            tripForm.ShowDialog();
        }

        private void houseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            HouseForm houseForm = new HouseForm();
            houseForm.ShowDialog();
        }

        private void jobToolStripMenuItem_Click(object sender, EventArgs e)
        {
            JobForm jobForm = new JobForm();
            jobForm.ShowDialog();
        }

        private void colonistTripToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ColonistTripAssignmentForm colonistTripAssignmentForm = new ColonistTripAssignmentForm();
            colonistTripAssignmentForm.ShowDialog();
        }

        private void astronautEJetToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AstronautEJetAssignmentForm astronautEJetAssignmentForm = new AstronautEJetAssignmentForm();
            astronautEJetAssignmentForm.ShowDialog();
        }

        private void colonistHouseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ColonistHouseAssignmentForm colonistHouseAssignmentForm = new ColonistHouseAssignmentForm();
            colonistHouseAssignmentForm.ShowDialog();
        }

        private void colonistJobToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ColonistJobAssignmentForm colonistJobAssignmentForm = new ColonistJobAssignmentForm();
            colonistJobAssignmentForm.ShowDialog();
        }

        private void reportsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ReportsForm reportsForm = new ReportsForm();
            reportsForm.ShowDialog();
        }
    }
}
