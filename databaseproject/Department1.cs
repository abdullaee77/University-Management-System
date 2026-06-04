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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace databaseproject
{
    public partial class Department1 : Form
    {
        SqlConnection con = new SqlConnection("Data Source=DESKTOP-7F5DFDR\\SQLEXPRESS;Initial Catalog=DB_project;Integrated Security=True;");

        public Department1()
        {
            InitializeComponent();
            showStudent();
        }
        void showStudent()
        {
            SqlCommand cmd = new SqlCommand("SELECT * FROM dbo.Department", con);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView.DataSource = dt;
        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void Department1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            SqlCommand cmd = new SqlCommand("DELETE FROM Department WHERE department_id = '" + txtprimary.Text + "'", con);
            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();
            showStudent();
            MessageBox.Show("Department has been deleted successfully", "Data Deleted");
        }

        private void button4_Click(object sender, EventArgs e)
        {
            SqlCommand cmd = new SqlCommand("INSERT INTO Department VALUES('" + txtname.Text + " ','" + txthod.Text + "','" + txtphone.Text + "','" + txtlocation.Text + "')", con);
            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();
            showStudent();
            MessageBox.Show("New Department has been added successfully", "Data Inserted");
        }

        private void button5_Click(object sender, EventArgs e)
        {
            this.Hide();
            Home1 home1 = new Home1();
            home1.ShowDialog();
            home1 = null;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            SqlCommand cmd = new SqlCommand("SELECT * FROM dbo.Department WHERE department_id = '" + txtprimary.Text + "'", con);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            if (dt.Rows.Count < 1)
            {
                MessageBox.Show("Department with this id not exist", "Message");
                return;
            }
            txtname.Text = dt.Rows[0][1].ToString();
            txthod.Text = dt.Rows[0][2].ToString();
            txtphone.Text = dt.Rows[0][3].ToString();
            txtlocation.Text = dt.Rows[0][4].ToString();
            btnedit.Visible = false;
            btnupdate.Visible = true;

        }

        private void btnupdate_Click(object sender, EventArgs e)
        {
            SqlCommand cmd = new SqlCommand("update Department set name = '" + txtname.Text + " ',HOD = '" + txthod.Text + "',phone = '" + txtphone.Text + "',location = '" + txtlocation.Text + "' WHERE department_id = '" + txtprimary.Text + "'", con);
            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();
            showStudent();
            MessageBox.Show(" Department has been updated successfully", "Data updated");

        }
    }
}
