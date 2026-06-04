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
    public partial class Exam1 : Form
    {
        SqlConnection con = new SqlConnection("Data Source=DESKTOP-7F5DFDR\\SQLEXPRESS;Initial Catalog=DB_project;Integrated Security=True;");

        public Exam1()
        {
            InitializeComponent();
            showExam();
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

            txtstudent.DataSource = dt;
            txtstudent.DisplayMember = "name";  // The column to display in ComboBox
            txtstudent.ValueMember = "student_id"; // The corresponding ID value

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
        void showExam()
        {
            SqlCommand cmd = new SqlCommand("SELECT * FROM dbo.Exam", con);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView.DataSource = dt;
        }

        private void Exam1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            SqlCommand cmd = new SqlCommand("DELETE FROM Exam WHERE exam_id = '" + txtprimary.Text + "'", con);
            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();
            showExam();
            MessageBox.Show("Exam has been deleted successfully", "Data Deleted");
        }

        private void button4_Click(object sender, EventArgs e)
        {
            SqlCommand cmd = new SqlCommand("INSERT INTO Exam VALUES('" + txtexamduration.Text + " ','" + txtexamdate.Text + "','" + txtexamtype.Text + "','" + txtstudent.SelectedValue + "','" + txtcourse.SelectedValue + "')", con);
            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();
            showExam();
            MessageBox.Show("New Exam has been added successfully", "Data Inserted");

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

        private void txtstudent_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (txtstudent.SelectedValue != null)
            {
                int selectedStudentID = (int)txtstudent.SelectedValue;
                // Do something with selectedStudentID if needed
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            SqlCommand cmd = new SqlCommand("update Exam set duration = '" + txtexamduration.Text + " ',date = '" + txtexamdate.Text + "',type = '" + txtexamtype.Text + " ',student_fid = '" + txtstudent.SelectedValue + "',course_fid = '" + txtcourse.SelectedValue + "' WHERE exam_id = '" + txtprimary.Text + "'", con);
            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();
            showExam();
            MessageBox.Show(" Exam has been updated successfully", "Data updated");
        }

        private void btnedit_Click(object sender, EventArgs e)
        {
            SqlCommand cmd = new SqlCommand("SELECT * FROM dbo.Exam WHERE exam_id = '" + txtprimary.Text + "'", con);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            if (dt.Rows.Count < 1)
            {
                MessageBox.Show("Exam with this id not exist", "Message");
                return;
            }
            txtexamduration.Text = dt.Rows[0][1].ToString();
            txtexamdate.Text = dt.Rows[0][2].ToString();
            txtexamtype.Text = dt.Rows[0][3].ToString();
            txtstudent.SelectedValue = dt.Rows[0][4].ToString();
            txtcourse.SelectedValue = dt.Rows[0][5].ToString();
            btnedit.Visible = false;
            btnupdate.Visible = true;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
