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
    public partial class Attendance1 : Form
    {
        SqlConnection con = new SqlConnection("Data Source=DESKTOP-7F5DFDR\\SQLEXPRESS;Initial Catalog=DB_project;Integrated Security=True;");

        public Attendance1()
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

            txtstudentid.DataSource = dt;
            txtstudentid.DisplayMember = "name";  // The column to display in ComboBox
            txtstudentid.ValueMember = "student_id"; // The corresponding ID value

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
            SqlCommand cmd = new SqlCommand("SELECT * FROM dbo.Attendance", con);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView.DataSource = dt;
        }
        private void txtstudentid_TextChanged(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            SqlCommand cmd = new SqlCommand("INSERT INTO Attendance VALUES('" + txtdate.Text + " ','" + txtstatus.Text + "','" + txtstudentid.SelectedValue + "','" + txtcourse.SelectedValue + "')", con);
            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();
            showStudent();
            MessageBox.Show("New Attendance has been added successfully", "Data Inserted");

        }

        private void button1_Click(object sender, EventArgs e)
        {
            SqlCommand cmd = new SqlCommand("DELETE FROM Attendance WHERE attendance_id = '" + txtprimary.Text + "'", con);
            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();
            showStudent();
            MessageBox.Show("Attendance has been deleted successfully", "Data Deleted");
        }

        private void Attendance1_Load(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {
            this.Hide();
            Home1 home1 = new Home1();
            home1.ShowDialog();
            home1 = null;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void txtstudentid_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (txtstudentid.SelectedValue != null)
            {
                int selectedStudentID = (int)txtstudentid.SelectedValue;
                // Do something with selectedStudentID if needed
            }
        }

        private void txtcourse_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (txtcourse.SelectedValue != null)
            {
                int selectedCourseID = (int)txtcourse.SelectedValue;
                // Do something with selectedCourseID if needed
            }
        }

        private void btnedit_Click(object sender, EventArgs e)
        {
            SqlCommand cmd = new SqlCommand("SELECT * FROM dbo.Attendance WHERE attendance_id = '" + txtprimary.Text + "'", con);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            if (dt.Rows.Count < 1)
            {
                MessageBox.Show("Attendance with this id not exist", "Message");
                return;
            }
            txtdate.Text = dt.Rows[0][1].ToString();
            txtstatus.Text = dt.Rows[0][2].ToString();
            txtstudentid.SelectedValue = dt.Rows[0][3].ToString();
            txtcourse.SelectedValue = dt.Rows[0][4].ToString();
            btnedit.Visible = false;
            btnupdate.Visible = true;
        }

        private void btnupdate_Click(object sender, EventArgs e)
        {
            SqlCommand cmd = new SqlCommand("update Attendance set date = '" + txtdate.Text + " ',status = '" + txtstatus.Text + "',student_fid = '" + txtstudentid.SelectedValue + "',course_fid = '" + txtcourse.SelectedValue + "' WHERE attendance_id = '" + txtprimary.Text + "'", con);
            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();
            showStudent();
            MessageBox.Show(" Attendance has been updated successfully", "Data updated");
        }
    }
}
