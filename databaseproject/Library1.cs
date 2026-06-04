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
    public partial class Library1 : Form
    {
        SqlConnection con = new SqlConnection("Data Source=DESKTOP-7F5DFDR\\SQLEXPRESS;Initial Catalog=DB_project;Integrated Security=True;");

        public Library1()
        {
            InitializeComponent();
            showLibrary();
            LoadComboBoxData();
        }
        private void LoadComboBoxData()
        {
            string query = "SELECT department_id, name FROM dbo.Department";
            SqlCommand cmd = new SqlCommand(query, con);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);

            txtdepartment.DataSource = dt;
            txtdepartment.DisplayMember = "name";  // The column to display in ComboBox
            txtdepartment.ValueMember = "department_id"; // The corresponding ID value
        }
        void showLibrary()
        {
            SqlCommand cmd = new SqlCommand("SELECT * FROM dbo.Library", con);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView.DataSource = dt;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            SqlCommand cmd = new SqlCommand("INSERT INTO Library VALUES('" + txtlibraryname.Text + " ','" + txtlibrarylocation.Text + "','" + txtlibraryno.Text + "','" + txtlibraryfee.Text + "','" + txtdepartment.SelectedValue + "')", con);
            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();
            showLibrary();
            MessageBox.Show("New Library has been added successfully", "Data Inserted");

        }

        private void txtlibraryname_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            SqlCommand cmd = new SqlCommand("DELETE FROM Library WHERE library_id = '" + txtprimary.Text + "'", con);
            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();
            showLibrary();
            MessageBox.Show("Library has been deleted successfully", "Data Deleted");
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {
            this.Hide();
            Home1 home1 = new Home1();
            home1.ShowDialog();
            home1 = null;
        }

        private void Library1_Load(object sender, EventArgs e)
        {

        }

        private void txtstd_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (txtdepartment.SelectedValue != null)
            {
                int selectedDepartmentID = (int)txtdepartment.SelectedValue;

            }
        }

        private void button2_Click(object sender, EventArgs e)
        {

            SqlCommand cmd = new SqlCommand("SELECT * FROM dbo.Library WHERE library_id = '" + txtprimary.Text + "'", con);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            if (dt.Rows.Count < 1)
            {
                MessageBox.Show("Library with this id not exist", "Message");
                return;
            }
            txtlibraryname.Text = dt.Rows[0][1].ToString();
            txtlibrarylocation.Text = dt.Rows[0][2].ToString();
            txtlibraryno.Text = dt.Rows[0][3].ToString();
            txtlibraryfee.Text = dt.Rows[0][4].ToString();
            txtdepartment.SelectedValue = dt.Rows[0][5].ToString();
            btnedit.Visible = false;
            btnupdate.Visible = true;
        }

        private void txtmodify_Click(object sender, EventArgs e)
        {
            SqlCommand cmd = new SqlCommand("update Library set name = '" + txtlibraryname.Text + " ',location = '" + txtlibrarylocation.Text + "',NoOfBooks = '" + txtlibraryno.Text + " ',department_fid = '" + txtdepartment.SelectedValue + "' WHERE library_id = '" + txtprimary.Text + "'", con);
            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();
            showLibrary();
            MessageBox.Show(" Library has been updated successfully", "Data updated");
        }
    }
}
