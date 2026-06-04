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

namespace databaseproject
{
    public partial class Login1 : Form
    {
        SqlConnection con = new SqlConnection("Data Source=DESKTOP-7F5DFDR\\SQLEXPRESS;Initial Catalog=DB_project;Integrated Security=True;");

        public Login1()
        {
            InitializeComponent();
            txtloginpass.PasswordChar = '•';

        }
      

        private void button4_Click(object sender, EventArgs e)
        {
            string username = txtloginusername.Text;
            string password = txtloginpass.Text;

            // Check if the username and password match the expected values
            if (username == "a" && password == "a")
            {
                MessageBox.Show("Login successful!");

                // Optionally, hide the login form and show the home form
                this.Hide();
                Home1 home1 = new Home1();
                home1.ShowDialog();
                home1 = null;
            }
            else
            {
                MessageBox.Show("Incorrect username or password.");
            }
        }

        private void txtloginusername_TextChanged(object sender, EventArgs e)
        {

        }

        private void btndelete_Click(object sender, EventArgs e)
        {
        }

        private void Login1_Load(object sender, EventArgs e)
        {

        }

        private void dataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
