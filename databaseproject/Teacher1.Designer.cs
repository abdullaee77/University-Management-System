namespace databaseproject
{
    partial class Teacher1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Teacher1));
            label1 = new Label();
            txtteacheremail = new TextBox();
            txtteacherphone = new TextBox();
            txtteacherdesignation = new TextBox();
            txtteachername = new TextBox();
            label2 = new Label();
            btndelete = new Button();
            btnedit = new Button();
            btnadd = new Button();
            dataGridView = new DataGridView();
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
            label1.ForeColor = SystemColors.ActiveCaptionText;
            label1.Location = new Point(232, 29);
            label1.Name = "label1";
            label1.Size = new Size(333, 36);
            label1.TabIndex = 1;
            label1.Text = "Teacher Entry Form";
            label1.Click += label1_Click;
            // 
            // txtteacheremail
            // 
            txtteacheremail.BackColor = Color.LightGray;
            txtteacheremail.Font = new Font("Times New Roman", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtteacheremail.Location = new Point(25, 271);
            txtteacheremail.Multiline = true;
            txtteacheremail.Name = "txtteacheremail";
            txtteacheremail.PlaceholderText = "Email";
            txtteacheremail.Size = new Size(179, 34);
            txtteacheremail.TabIndex = 3;
            // 
            // txtteacherphone
            // 
            txtteacherphone.BackColor = Color.LightGray;
            txtteacherphone.Font = new Font("Times New Roman", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtteacherphone.Location = new Point(25, 231);
            txtteacherphone.Multiline = true;
            txtteacherphone.Name = "txtteacherphone";
            txtteacherphone.PlaceholderText = "Phone";
            txtteacherphone.Size = new Size(179, 34);
            txtteacherphone.TabIndex = 4;
            // 
            // txtteacherdesignation
            // 
            txtteacherdesignation.BackColor = Color.LightGray;
            txtteacherdesignation.Font = new Font("Times New Roman", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtteacherdesignation.Location = new Point(25, 191);
            txtteacherdesignation.Multiline = true;
            txtteacherdesignation.Name = "txtteacherdesignation";
            txtteacherdesignation.PlaceholderText = "Designation";
            txtteacherdesignation.Size = new Size(179, 34);
            txtteacherdesignation.TabIndex = 5;
            // 
            // txtteachername
            // 
            txtteachername.BackColor = Color.LightGray;
            txtteachername.Font = new Font("Times New Roman", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtteachername.Location = new Point(25, 111);
            txtteachername.Multiline = true;
            txtteachername.Name = "txtteachername";
            txtteachername.PlaceholderText = "Full Name";
            txtteachername.Size = new Size(179, 34);
            txtteachername.TabIndex = 7;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Century", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = SystemColors.ActiveCaptionText;
            label2.Location = new Point(25, 83);
            label2.Name = "label2";
            label2.Size = new Size(158, 25);
            label2.TabIndex = 12;
            label2.Text = "Enter Details";
            // 
            // btndelete
            // 
            btndelete.BackColor = SystemColors.ActiveCaptionText;
            btndelete.Font = new Font("Times New Roman", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btndelete.ForeColor = Color.LightGray;
            btndelete.Location = new Point(149, 380);
            btndelete.Name = "btndelete";
            btndelete.Size = new Size(107, 34);
            btndelete.TabIndex = 13;
            btndelete.Text = "Delete";
            btndelete.UseVisualStyleBackColor = false;
            btndelete.Click += btndelete_Click;
            // 
            // btnedit
            // 
            btnedit.BackColor = SystemColors.ActiveCaptionText;
            btnedit.Font = new Font("Times New Roman", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnedit.ForeColor = Color.LightGray;
            btnedit.Location = new Point(273, 380);
            btnedit.Name = "btnedit";
            btnedit.Size = new Size(107, 34);
            btnedit.TabIndex = 14;
            btnedit.Text = "Edit";
            btnedit.UseVisualStyleBackColor = false;
            btnedit.Click += btnedit_Click;
            // 
            // btnadd
            // 
            btnadd.BackColor = SystemColors.ActiveCaptionText;
            btnadd.Font = new Font("Times New Roman", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnadd.ForeColor = Color.LightGray;
            btnadd.Location = new Point(25, 380);
            btnadd.Name = "btnadd";
            btnadd.Size = new Size(107, 34);
            btnadd.TabIndex = 16;
            btnadd.Text = "Add";
            btnadd.UseVisualStyleBackColor = false;
            btnadd.Click += button4_Click;
            // 
            // dataGridView
            // 
            dataGridView.BackgroundColor = Color.LightGray;
            dataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView.Location = new Point(241, 111);
            dataGridView.Name = "dataGridView";
            dataGridView.Size = new Size(531, 234);
            dataGridView.TabIndex = 17;
            // 
            // button1
            // 
            button1.BackColor = SystemColors.ActiveCaptionText;
            button1.Font = new Font("Times New Roman", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button1.ForeColor = Color.LightGray;
            button1.Location = new Point(682, 29);
            button1.Name = "button1";
            button1.Size = new Size(90, 33);
            button1.TabIndex = 28;
            button1.Text = "Back";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // txtprimary
            // 
            txtprimary.BackColor = Color.LightGray;
            txtprimary.Font = new Font("Times New Roman", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtprimary.Location = new Point(119, 311);
            txtprimary.Multiline = true;
            txtprimary.Name = "txtprimary";
            txtprimary.PlaceholderText = "Enter ID";
            txtprimary.Size = new Size(85, 34);
            txtprimary.TabIndex = 29;
            // 
            // comboboxid
            // 
            comboboxid.BackColor = Color.LightGray;
            comboboxid.Font = new Font("Times New Roman", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            comboboxid.ForeColor = Color.DimGray;
            comboboxid.FormatString = "Department";
            comboboxid.FormattingEnabled = true;
            comboboxid.Location = new Point(25, 154);
            comboboxid.Name = "comboboxid";
            comboboxid.Size = new Size(179, 31);
            comboboxid.TabIndex = 32;
            comboboxid.Text = "Department";
            comboboxid.SelectedIndexChanged += comboboxid_SelectedIndexChanged;
            // 
            // btnupdate
            // 
            btnupdate.BackColor = SystemColors.ActiveCaptionText;
            btnupdate.Font = new Font("Times New Roman", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnupdate.ForeColor = Color.LightGray;
            btnupdate.Location = new Point(273, 380);
            btnupdate.Name = "btnupdate";
            btnupdate.Size = new Size(107, 34);
            btnupdate.TabIndex = 33;
            btnupdate.Text = "Update";
            btnupdate.UseVisualStyleBackColor = false;
            btnupdate.Visible = false;
            btnupdate.Click += btnupdate_Click;
            // 
            // Teacher1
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
            Controls.Add(dataGridView);
            Controls.Add(btnadd);
            Controls.Add(btnedit);
            Controls.Add(btndelete);
            Controls.Add(label2);
            Controls.Add(txtteachername);
            Controls.Add(txtteacherdesignation);
            Controls.Add(txtteacherphone);
            Controls.Add(txtteacheremail);
            Controls.Add(label1);
            Name = "Teacher1";
            Text = "Teacher1";
            Load += Teacher1_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtteacheremail;
        private TextBox txtteacherphone;
        private TextBox txtteacherdesignation;
        private TextBox txtteachername;
        private Label label2;
        private Button btndelete;
        private Button btnedit;
        private Button btnadd;
        private DataGridView dataGridView;
        private Button button1;
        private TextBox txtprimary;
        private ComboBox comboboxid;
        private Button btnupdate;
    }
}