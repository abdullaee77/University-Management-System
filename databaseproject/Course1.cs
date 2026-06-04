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
    public partial class Course1 : Form
    {
        SqlConnection con = new SqlConnection("Data Source=DESKTOP-7F5DFDR\\SQLEXPRESS;Initial Catalog=DB_project;Integrated Security=True;");

        public Course1()
        {
            InitializeComponent();
            showStudent();
            LoadComboBoxData();
        }
        private void LoadComboBoxData()
        {
            string query = "SELECT department_id, name FROM dbo.Department";
            SqlCommand cmd = new SqlCommand(query, con);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);

            txtcoursedepartment.DataSource = dt;
            txtcoursedepartment.DisplayMember = "name";  // The column to display in ComboBox
            txtcoursedepartment.ValueMember = "department_id"; // The corresponding ID value
        }
        void showStudent()
        {
            SqlCommand cmd = new SqlCommand("SELECT * FROM dbo.Course", con);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView.DataSource = dt;
        }

        private void Course1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            SqlCommand cmd = new SqlCommand("DELETE FROM Course WHERE course_id = '" + txtprimary.Text + "'", con);
            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();
            showStudent();
            MessageBox.Show("Course has been deleted successfully", "Data Deleted");
        }

        private void button4_Click(object sender, EventArgs e)
        {
            SqlCommand cmd = new SqlCommand("INSERT INTO Course VALUES('" + txtcoursename.Text + " ','" + txtcoursehours.Text + "','" + txtcourseduration.Text + "','" + txtcoursedepartment.SelectedValue + "')", con);
            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();
            showStudent();
            MessageBox.Show("New Course has been added successfully", "Data Inserted");

        }

        private void button5_Click(object sender, EventArgs e)
        {
            this.Hide();
            Home1 home1 = new Home1();
            home1.ShowDialog();
            home1 = null;
        }

        private void txtdepartment_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (txtcoursedepartment.SelectedValue != null)
            {
                int selectedDepartmentID = (int)txtcoursedepartment.SelectedValue;

            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            SqlCommand cmd = new SqlCommand("SELECT * FROM dbo.Course WHERE course_id = '" + txtprimary.Text + "'", con);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            if (dt.Rows.Count < 1)
            {
                MessageBox.Show("Course with this id not exist", "Message");
                return;
            }
            txtcoursename.Text = dt.Rows[0][1].ToString();
            txtcoursehours.Text = dt.Rows[0][2].ToString();
            txtcourseduration.Text = dt.Rows[0][3].ToString();
            txtcoursedepartment.SelectedValue = dt.Rows[0][4].ToString();
            btnedit.Visible = false;
            btnupdate.Visible = true;
        }

        private void btnupdate_Click(object sender, EventArgs e)
        {

            SqlCommand cmd = new SqlCommand("update Course set name = '" + txtcoursename.Text + " ',credit_hours = '" + txtcoursehours.Text + "',duration = '" + txtcourseduration.Text + "',department_fid = '" + txtcoursedepartment.SelectedValue + "' WHERE course_id = '" + txtprimary.Text + "'", con);
            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();
            showStudent();
            MessageBox.Show(" Course has been updated successfully", "Data updated");
        }
    }
}
