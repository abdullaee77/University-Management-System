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
    public partial class Teacher1 : Form
    {
        SqlConnection con = new SqlConnection("Data Source=DESKTOP-7F5DFDR\\SQLEXPRESS;Initial Catalog=DB_project;Integrated Security=True;");

        public Teacher1()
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

            comboboxid.DataSource = dt;
            comboboxid.DisplayMember = "name";  // The column to display in ComboBox
            comboboxid.ValueMember = "department_id"; // The corresponding ID value
        }
        void showStudent()
        {
            SqlCommand cmd = new SqlCommand("SELECT * FROM dbo.Teacher", con);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView.DataSource = dt;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Teacher1_Load(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            SqlCommand cmd = new SqlCommand("INSERT INTO Teacher VALUES('" + txtteachername.Text + " ','" + txtteacherphone.Text + "','" + txtteacherdesignation.Text + "','" + txtteacheremail.Text + "','" + comboboxid.SelectedValue + "')", con);
            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();
            showStudent();
            MessageBox.Show("New Teacher has been added successfully", "Data Inserted");
        }

        private void btndelete_Click(object sender, EventArgs e)
        {

            SqlCommand cmd = new SqlCommand("DELETE FROM Teacher WHERE teacher_id = '" + txtprimary.Text + "'", con);
            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();
            showStudent();
            MessageBox.Show("Teacher has been deleted successfully", "Data Deleted");
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            Home1 home1 = new Home1();
            home1.ShowDialog();
            home1 = null;
        }

        private void btnedit_Click(object sender, EventArgs e)
        {
            SqlCommand cmd = new SqlCommand("SELECT * FROM dbo.Teacher WHERE teacher_id = '" + txtprimary.Text + "'", con);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            if (dt.Rows.Count < 1)
            {
                MessageBox.Show("Teacher with this id not exist", "Message");
                return;
            }
            txtteachername.Text = dt.Rows[0][1].ToString();
            txtteacherphone.Text = dt.Rows[0][2].ToString();
            txtteacherdesignation.Text = dt.Rows[0][3].ToString();
            txtteacheremail.Text = dt.Rows[0][4].ToString();
            comboboxid.Text = dt.Rows[0][5].ToString();
            btnedit.Visible = false;
            btnupdate.Visible = true;


        }

        private void comboboxid_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboboxid.SelectedValue != null)
            {
                int selectedDepartmentID = (int)comboboxid.SelectedValue;
           
            }
        }

        private void btnupdate_Click(object sender, EventArgs e)
        {
            SqlCommand cmd = new SqlCommand("update Teacher set name = '" + txtteachername.Text + " ',phone = '" + txtteacherphone.Text + "',designation = '" + txtteacherdesignation.Text + "',email = '" + txtteacheremail.Text + "',department_fid = '" + comboboxid.SelectedValue + "' WHERE teacher_id = '" + txtprimary.Text + "'", con);
            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();
            showStudent();
            MessageBox.Show(" Teacher has been updated successfully", "Data updated");
        }
    }
}
