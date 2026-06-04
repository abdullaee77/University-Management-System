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
    public partial class Student1 : Form
    {
        SqlConnection con = new SqlConnection("Data Source=DESKTOP-7F5DFDR\\SQLEXPRESS;Initial Catalog=DB_project;Integrated Security=True;");

        public Student1()
        {
            InitializeComponent();
            showStudent();
            LoadComboBoxData();
        }
        void showStudent()
        {
            SqlCommand cmd = new SqlCommand("SELECT * FROM dbo.Student", con);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView.DataSource = dt;
        }

        private void textBox6_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            SqlCommand cmd = new SqlCommand("DELETE FROM Student WHERE student_id = '" + txtprimary.Text + "'", con);
            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();
            showStudent();
            MessageBox.Show("Student has been deleted successfully", "Data Deleted");
        }


        private void btninsert_Click(object sender, EventArgs e)
        {
            SqlCommand cmd = new SqlCommand("INSERT INTO Student VALUES('" + txtstudentname.Text + " ','" + txtstudentrollno.Text + "','" + txtstudentdob.Text + "','" + txtstudentphone.Text + "','" + txtstudentemail.Text + "','" + comboboxid.SelectedValue + "')", con);
            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();
            showStudent();
            MessageBox.Show("New student has been added successfully", "Data Inserted");

        }

        private void txtstudentname_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnview_Click(object sender, EventArgs e)
        {
        }

        private void dataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            Home1 home1 = new Home1();
            home1.ShowDialog();
            home1 = null;
        }

        private void Student1_Load(object sender, EventArgs e)
        {

        }
        private void LoadComboBoxData()
        {
            string query = "SELECT department_id, name FROM dbo.Department";
            SqlCommand cmd = new SqlCommand(query, con);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);

            comboboxid.DataSource = dt;
            comboboxid.DisplayMember = "name";  // The column to display in ComboBox
            comboboxid.ValueMember = "department_id"; // The corresponding ID value
        }
        private void comboBoxid_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboboxid.SelectedValue != null)
            {
                int selectedDepartmentID = (int)comboboxid.SelectedValue;

            }
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            SqlCommand cmd = new SqlCommand("SELECT * FROM dbo.Student WHERE student_id = '" + txtprimary.Text + "'", con);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            if (dt.Rows.Count < 1)
            {
                MessageBox.Show("Student with this id not exist", "Message");
                return;
            }
            txtstudentname.Text = dt.Rows[0][1].ToString();
            txtstudentrollno.Text = dt.Rows[0][2].ToString();
            txtstudentdob.Text = dt.Rows[0][3].ToString();
            txtstudentphone.Text = dt.Rows[0][4].ToString();
            txtstudentemail.Text = dt.Rows[0][5].ToString();
            comboboxid.Text = dt.Rows[0][6].ToString();
            btnedit.Visible = false;
            btnupdate.Visible = true;
        }

        private void btnupdate_Click(object sender, EventArgs e)
        {
            SqlCommand cmd = new SqlCommand("update Student set name = '" + txtstudentname.Text + " ',rollno = '" + txtstudentrollno.Text + "',dob = '" + txtstudentdob.Text + "',phone = '" + txtstudentphone.Text + "',email = '" + txtstudentemail.Text + "',department_fid = '" + comboboxid.SelectedValue + "' WHERE student_id = '" + txtprimary.Text + "'", con);
            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();
            showStudent();
            MessageBox.Show(" Student has been updated successfully", "Data updated");
        }

        private void txtstudentdob_TextChanged(object sender, EventArgs e)
        {

        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {
         
        }
    }
}
