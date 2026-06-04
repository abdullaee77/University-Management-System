namespace databaseproject
{
    partial class Student1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Student1));
            label1 = new Label();
            txtstudentname = new TextBox();
            txtstudentemail = new TextBox();
            txtstudentphone = new TextBox();
            txtstudentdob = new TextBox();
            txtstudentrollno = new TextBox();
            btninsert = new Button();
            btndelete = new Button();
            label2 = new Label();
            dataGridView = new DataGridView();
            btnedit = new Button();
            button1 = new Button();
            txtprimary = new TextBox();
            comboboxid = new ComboBox();
            btnupdate = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Lucida Handwriting", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ButtonHighlight;
            label1.Location = new Point(260, 28);
            label1.Name = "label1";
            label1.Size = new Size(331, 36);
            label1.TabIndex = 0;
            label1.Text = "Student Entry Form";
            // 
            // txtstudentname
            // 
            txtstudentname.BackColor = Color.LightGray;
            txtstudentname.Font = new Font("Times New Roman", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtstudentname.Location = new Point(35, 59);
            txtstudentname.Multiline = true;
            txtstudentname.Name = "txtstudentname";
            txtstudentname.PlaceholderText = "Full Name";
            txtstudentname.Size = new Size(179, 34);
            txtstudentname.TabIndex = 1;
            txtstudentname.TextChanged += txtstudentname_TextChanged;
            // 
            // txtstudentemail
            // 
            txtstudentemail.BackColor = Color.LightGray;
            txtstudentemail.Font = new Font("Times New Roman", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtstudentemail.Location = new Point(35, 219);
            txtstudentemail.Multiline = true;
            txtstudentemail.Name = "txtstudentemail";
            txtstudentemail.PlaceholderText = "Email";
            txtstudentemail.Size = new Size(179, 34);
            txtstudentemail.TabIndex = 2;
            // 
            // txtstudentphone
            // 
            txtstudentphone.BackColor = Color.LightGray;
            txtstudentphone.Font = new Font("Times New Roman", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtstudentphone.Location = new Point(35, 179);
            txtstudentphone.Multiline = true;
            txtstudentphone.Name = "txtstudentphone";
            txtstudentphone.PlaceholderText = "Phone";
            txtstudentphone.Size = new Size(179, 34);
            txtstudentphone.TabIndex = 3;
            txtstudentphone.TextChanged += textBox3_TextChanged;
            // 
            // txtstudentdob
            // 
            txtstudentdob.BackColor = Color.LightGray;
            txtstudentdob.Font = new Font("Times New Roman", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtstudentdob.Location = new Point(35, 139);
            txtstudentdob.Multiline = true;
            txtstudentdob.Name = "txtstudentdob";
            txtstudentdob.PlaceholderText = "Date of Birth";
            txtstudentdob.Size = new Size(179, 34);
            txtstudentdob.TabIndex = 4;
            txtstudentdob.TextChanged += txtstudentdob_TextChanged;
            // 
            // txtstudentrollno
            // 
            txtstudentrollno.BackColor = Color.LightGray;
            txtstudentrollno.Font = new Font("Times New Roman", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtstudentrollno.Location = new Point(35, 99);
            txtstudentrollno.Multiline = true;
            txtstudentrollno.Name = "txtstudentrollno";
            txtstudentrollno.PlaceholderText = "Roll No";
            txtstudentrollno.Size = new Size(179, 34);
            txtstudentrollno.TabIndex = 6;
            txtstudentrollno.TextChanged += textBox6_TextChanged;
            // 
            // btninsert
            // 
            btninsert.BackColor = SystemColors.ActiveCaptionText;
            btninsert.Font = new Font("Times New Roman", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btninsert.ForeColor = Color.LightGray;
            btninsert.Location = new Point(35, 387);
            btninsert.Name = "btninsert";
            btninsert.Size = new Size(107, 34);
            btninsert.TabIndex = 7;
            btninsert.Text = "Add";
            btninsert.UseVisualStyleBackColor = false;
            btninsert.Click += btninsert_Click;
            // 
            // btndelete
            // 
            btndelete.BackColor = SystemColors.ActiveCaptionText;
            btndelete.Font = new Font("Times New Roman", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btndelete.ForeColor = Color.LightGray;
            btndelete.Location = new Point(160, 387);
            btndelete.Name = "btndelete";
            btndelete.Size = new Size(112, 34);
            btndelete.TabIndex = 8;
            btndelete.Text = "Delete";
            btndelete.UseVisualStyleBackColor = false;
            btndelete.Click += button2_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Century", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = SystemColors.ActiveCaptionText;
            label2.Location = new Point(35, 31);
            label2.Name = "label2";
            label2.Size = new Size(158, 25);
            label2.TabIndex = 11;
            label2.Text = "Enter Details";
            // 
            // dataGridView
            // 
            dataGridView.BackgroundColor = Color.LightGray;
            dataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView.Location = new Point(244, 114);
            dataGridView.Name = "dataGridView";
            dataGridView.Size = new Size(531, 234);
            dataGridView.TabIndex = 12;
            dataGridView.CellContentClick += dataGridView_CellContentClick;
            // 
            // btnedit
            // 
            btnedit.BackColor = SystemColors.ActiveCaptionText;
            btnedit.Font = new Font("Times New Roman", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnedit.ForeColor = Color.LightGray;
            btnedit.Location = new Point(290, 387);
            btnedit.Name = "btnedit";
            btnedit.Size = new Size(107, 34);
            btnedit.TabIndex = 26;
            btnedit.Text = "Edit";
            btnedit.UseVisualStyleBackColor = false;
            btnedit.Click += button2_Click_1;
            // 
            // button1
            // 
            button1.BackColor = SystemColors.ActiveCaptionText;
            button1.Font = new Font("Times New Roman", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button1.ForeColor = Color.LightGray;
            button1.Location = new Point(685, 31);
            button1.Name = "button1";
            button1.Size = new Size(90, 33);
            button1.TabIndex = 27;
            button1.Text = "Back";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // txtprimary
            // 
            txtprimary.BackColor = Color.LightGray;
            txtprimary.Font = new Font("Times New Roman", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtprimary.Location = new Point(129, 314);
            txtprimary.Multiline = true;
            txtprimary.Name = "txtprimary";
            txtprimary.PlaceholderText = "Enter ID";
            txtprimary.Size = new Size(85, 34);
            txtprimary.TabIndex = 30;
            // 
            // comboboxid
            // 
            comboboxid.BackColor = Color.LightGray;
            comboboxid.Font = new Font("Times New Roman", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            comboboxid.ForeColor = Color.DimGray;
            comboboxid.FormatString = "Department";
            comboboxid.FormattingEnabled = true;
            comboboxid.Location = new Point(35, 259);
            comboboxid.Name = "comboboxid";
            comboboxid.Size = new Size(179, 31);
            comboboxid.TabIndex = 31;
            comboboxid.Text = "Department";
            comboboxid.SelectedIndexChanged += comboBoxid_SelectedIndexChanged;
            // 
            // btnupdate
            // 
            btnupdate.BackColor = SystemColors.ActiveCaptionText;
            btnupdate.Font = new Font("Times New Roman", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnupdate.ForeColor = Color.LightGray;
            btnupdate.Location = new Point(290, 387);
            btnupdate.Name = "btnupdate";
            btnupdate.Size = new Size(107, 34);
            btnupdate.TabIndex = 34;
            btnupdate.Text = "Update";
            btnupdate.UseVisualStyleBackColor = false;
            btnupdate.Visible = false;
            btnupdate.Click += btnupdate_Click;
            // 
            // Student1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(800, 450);
            Controls.Add(btnupdate);
            Controls.Add(comboboxid);
            Controls.Add(txtprimary);
            Controls.Add(button1);
            Controls.Add(btnedit);
            Controls.Add(dataGridView);
            Controls.Add(label2);
            Controls.Add(btndelete);
            Controls.Add(btninsert);
            Controls.Add(txtstudentrollno);
            Controls.Add(txtstudentdob);
            Controls.Add(txtstudentphone);
            Controls.Add(txtstudentemail);
            Controls.Add(txtstudentname);
            Controls.Add(label1);
            Name = "Student1";
            Text = "Department";
            Load += Student1_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtstudentname;
        private TextBox txtstudentemail;
        private TextBox txtstudentphone;
        private TextBox txtstudentdob;
        private TextBox txtstudentrollno;
        private Button btninsert;
        private Button btndelete;
        private Label label2;
        private DataGridView dataGridView;
        private Button btnedit;
        private Button button1;
        private TextBox txtprimary;
        private ComboBox comboboxid;
        private Button btnupdate;
    }
}