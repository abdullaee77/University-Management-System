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
using System.Xml.Linq;

namespace databaseproject
{

    public partial class Fee1 : Form
    {
        SqlConnection con = new SqlConnection("Data Source=DESKTOP-7F5DFDR\\SQLEXPRESS;Initial Catalog=DB_project;Integrated Security=True;");

        public Fee1()
        {
            InitializeComponent();
            showStudent();
            LoadComboBoxData();
        }
        private void LoadComboBoxData()
        {
            // Load data for student ComboBox
            string query = "SELECT student_id, name FROM dbo.Student";
            SqlCommand cmd = new SqlCommand(query, con);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);

            txtstd.DataSource = dt;
            txtstd.DisplayMember = "name";  // The column to display in ComboBox
            txtstd.ValueMember = "student_id"; // The corresponding ID value

            // Load data for course ComboBox
            string coursequery = "SELECT course_id, name FROM dbo.Course";
            SqlCommand coursecmd = new SqlCommand(coursequery, con);
            SqlDataAdapter courseda = new SqlDataAdapter(coursecmd);
            DataTable coursedt = new DataTable();
            courseda.Fill(coursedt);

            txtcourse.DataSource = coursedt;
            txtcourse.DisplayMember = "name";  // The column to display in ComboBox
            txtcourse.ValueMember = "course_id"; // The corresponding ID value
        }
        void showStudent()
        {
            SqlCommand cmd = new SqlCommand("SELECT * FROM dbo.Fee", con);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView.DataSource = dt;
        }

        private void Fee1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            SqlCommand cmd = new SqlCommand("DELETE FROM Fee WHERE fee_id = '" + txtprimary.Text + "'", con);
            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();
            showStudent();
            MessageBox.Show("Fee has been deleted successfully", "Data Deleted");
        }

        private void button4_Click(object sender, EventArgs e)
        {
            SqlCommand cmd = new SqlCommand("INSERT INTO Fee VALUES('" + txtamount.Text + " ','" + txtdate.Text + "','" + txtstatus.Text + "','" + txtstd.SelectedValue + "','" + txtcourse.SelectedValue + "')", con);
            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();
            showStudent();
            MessageBox.Show("New Fee has been added successfully", "Data Inserted");
        }

        private void button5_Click(object sender, EventArgs e)
        {
            this.Hide();
            Home1 home1 = new Home1();
            home1.ShowDialog();
            home1 = null;
        }

        private void txtcourse_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (txtcourse.SelectedValue != null)
            {
                int selectedCourseID = (int)txtcourse.SelectedValue;
                // Do something with selectedCourseID if needed
            }
        }

        private void txtstd_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (txtstd.SelectedValue != null)
            {
                int selectedStudentID = (int)txtstd.SelectedValue;
                // Do something with selectedStudentID if needed
            }
        }

        private void btnedit_Click(object sender, EventArgs e)
        {

            SqlCommand cmd = new SqlCommand("SELECT * FROM dbo.Fee WHERE fee_id = '" + txtprimary.Text + "'", con);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            if (dt.Rows.Count < 1)
            {
                MessageBox.Show("Fee with this id not exist", "Message");
                return;
            }
            txtamount.Text = dt.Rows[0][1].ToString();
            txtdate.Text = dt.Rows[0][2].ToString();
            txtstatus.Text = dt.Rows[0][3].ToString();
            txtstd.SelectedValue = dt.Rows[0][4].ToString();
            txtcourse.SelectedValue = dt.Rows[0][5].ToString();
            btnedit.Visible = false;
            btnupdate.Visible = true;
        }

        private void btnupdate_Click(object sender, EventArgs e)
        {
            SqlCommand cmd = new SqlCommand("update Fee set amount = '" + txtamount.Text + " ',date = '" + txtdate.Text + "',status = '" + txtstatus.Text + "',student_fid = '" + txtstd.SelectedValue + "',course_fid = '" + txtcourse.SelectedValue + "' WHERE fee_id = '" + txtprimary.Text + "'", con);
            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();
            showStudent();
            MessageBox.Show(" Fee has been updated successfully", "Data updated");
        }
    }
}
