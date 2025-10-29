using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace MarsColonization
{
    public partial class AdminForm : Form
    {
        public AdminForm()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (usernameBox.Text == "")
            {
                MessageBox.Show("Enter the Username");
            }
            else if (passwordBox.Text == "")
            {
                MessageBox.Show("Enter the Password");
            }
            else
            {
                try
                {
                    SqlConnection conn = DatabaseConnection.GetConnection();
                    SqlCommand cmd = new SqlCommand("select * from Admin_tbl where AdminUsername = @Username and AdminPassword = @Password", conn);
                    cmd.Parameters.AddWithValue("@Username", usernameBox.Text);
                    cmd.Parameters.AddWithValue("@Password", passwordBox.Text);
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    if (dt.Rows.Count > 0)
                    {
                        MessageBox.Show("Login Successful!");
                        this.Hide();
                        MainForm obj = new MainForm();
                        obj.Show();
                    }
                    else
                    {
                        MessageBox.Show("Employee No. or Password is incorrect");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("" + ex);
                }
            }

        }
    }
}


