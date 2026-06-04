namespace databaseproject
{
    public partial class Home1 : Form
    {
        public Home1()
        {
            InitializeComponent();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            this.Hide();
            Course1 course1 = new Course1();
            course1.ShowDialog();
            course1 = null;

        }

        private void button5_Click(object sender, EventArgs e)
        {
            this.Hide();
            Fee1 fee1 = new Fee1();
            fee1.ShowDialog();
            fee1 = null;

        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            Student1 student1 = new Student1();
            student1.ShowDialog();
            student1 = null;

        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            Teacher1 teacher1 = new Teacher1();
            teacher1.ShowDialog();
            teacher1 = null;

        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Hide();
            Department1 department1 = new Department1();
            department1.ShowDialog();
            department1 = null;

        }

        private void button8_Click(object sender, EventArgs e)
        {
            this.Hide();
            Exam1 exam1 = new Exam1();
            exam1.ShowDialog();
            exam1 = null;

        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Hide();
            Login1 login1 = new Login1();
            login1.ShowDialog();
            login1 = null;


        }

        private void button6_Click(object sender, EventArgs e)
        {
            this.Hide();
            Library1 library1 = new Library1();
            library1.ShowDialog();
            library1 = null;

        }

        private void Home1_Load(object sender, EventArgs e)
        {

        }

        private void button9_Click(object sender, EventArgs e)
        {
            this.Hide();
            Login1 login1 = new Login1();
            login1.ShowDialog();
            login1 = null;

        }

        private void button4_Click_1(object sender, EventArgs e)
        {
            this.Hide();
            Attendance1 attendance1 = new Attendance1();
            attendance1.ShowDialog();
            attendance1 = null;
        }
    }
}
