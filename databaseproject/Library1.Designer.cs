namespace databaseproject
{
    partial class Library1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Library1));
            button4 = new Button();
            btnedit = new Button();
            button1 = new Button();
            label2 = new Label();
            txtlibraryname = new TextBox();
            txtlibrarylocation = new TextBox();
            txtlibraryno = new TextBox();
            txtlibraryfee = new TextBox();
            label1 = new Label();
            dataGridView = new DataGridView();
            button5 = new Button();
            txtprimary = new TextBox();
            txtdepartment = new ComboBox();
            btnupdate = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView).BeginInit();
            SuspendLayout();
            // 
            // button4
            // 
            button4.BackColor = SystemColors.ActiveCaptionText;
            button4.Font = new Font("Times New Roman", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button4.ForeColor = Color.LightGray;
            button4.Location = new Point(33, 388);
            button4.Name = "button4";
            button4.Size = new Size(107, 34);
            button4.TabIndex = 27;
            button4.Text = "Add";
            button4.UseVisualStyleBackColor = false;
            button4.Click += button4_Click;
            // 
            // btnedit
            // 
            btnedit.BackColor = SystemColors.ActiveCaptionText;
            btnedit.Font = new Font("Times New Roman", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnedit.ForeColor = Color.LightGray;
            btnedit.Location = new Point(281, 388);
            btnedit.Name = "btnedit";
            btnedit.Size = new Size(107, 34);
            btnedit.TabIndex = 25;
            btnedit.Text = "Edit";
            btnedit.UseVisualStyleBackColor = false;
            btnedit.Click += button2_Click;
            // 
            // button1
            // 
            button1.BackColor = SystemColors.ActiveCaptionText;
            button1.Font = new Font("Times New Roman", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button1.ForeColor = Color.LightGray;
            button1.Location = new Point(157, 388);
            button1.Name = "button1";
            button1.Size = new Size(107, 34);
            button1.TabIndex = 24;
            button1.Text = "Delete";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Century", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = SystemColors.ActiveCaptionText;
            label2.Location = new Point(33, 67);
            label2.Name = "label2";
            label2.Size = new Size(158, 25);
            label2.TabIndex = 23;
            label2.Text = "Enter Details";
            // 
            // txtlibraryname
            // 
            txtlibraryname.BackColor = Color.LightGray;
            txtlibraryname.Font = new Font("Times New Roman", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtlibraryname.Location = new Point(33, 95);
            txtlibraryname.Multiline = true;
            txtlibraryname.Name = "txtlibraryname";
            txtlibraryname.PlaceholderText = "Library Name";
            txtlibraryname.Size = new Size(179, 34);
            txtlibraryname.TabIndex = 22;
            txtlibraryname.TextChanged += txtlibraryname_TextChanged;
            // 
            // txtlibrarylocation
            // 
            txtlibrarylocation.BackColor = Color.LightGray;
            txtlibrarylocation.Font = new Font("Times New Roman", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtlibrarylocation.Location = new Point(33, 135);
            txtlibrarylocation.Multiline = true;
            txtlibrarylocation.Name = "txtlibrarylocation";
            txtlibrarylocation.PlaceholderText = "Location";
            txtlibrarylocation.Size = new Size(179, 34);
            txtlibrarylocation.TabIndex = 21;
            // 
            // txtlibraryno
            // 
            txtlibraryno.BackColor = Color.LightGray;
            txtlibraryno.Font = new Font("Times New Roman", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtlibraryno.Location = new Point(33, 175);
            txtlibraryno.Multiline = true;
            txtlibraryno.Name = "txtlibraryno";
            txtlibraryno.PlaceholderText = "No of Books";
            txtlibraryno.Size = new Size(179, 34);
            txtlibraryno.TabIndex = 20;
            // 
            // txtlibraryfee
            // 
            txtlibraryfee.BackColor = Color.LightGray;
            txtlibraryfee.Font = new Font("Times New Roman", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtlibraryfee.Location = new Point(33, 215);
            txtlibraryfee.Multiline = true;
            txtlibraryfee.Name = "txtlibraryfee";
            txtlibraryfee.PlaceholderText = "Membership Fee";
            txtlibraryfee.Size = new Size(179, 34);
            txtlibraryfee.TabIndex = 28;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Lucida Handwriting", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ActiveCaptionText;
            label1.Location = new Point(223, 38);
            label1.Name = "label1";
            label1.RightToLeft = RightToLeft.No;
            label1.Size = new Size(326, 36);
            label1.TabIndex = 29;
            label1.Text = "Library Entry Form";
            label1.Click += label1_Click;
            // 
            // dataGridView
            // 
            dataGridView.BackgroundColor = Color.LightGray;
            dataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView.Location = new Point(237, 119);
            dataGridView.Name = "dataGridView";
            dataGridView.Size = new Size(531, 234);
            dataGridView.TabIndex = 30;
            // 
            // button5
            // 
            button5.BackColor = SystemColors.ActiveCaptionText;
            button5.Font = new Font("Times New Roman", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button5.ForeColor = Color.LightGray;
            button5.Location = new Point(678, 38);
            button5.Name = "button5";
            button5.Size = new Size(90, 33);
            button5.TabIndex = 32;
            button5.Text = "Back";
            button5.UseVisualStyleBackColor = false;
            button5.Click += button5_Click;
            // 
            // txtprimary
            // 
            txtprimary.BackColor = Color.LightGray;
            txtprimary.Font = new Font("Times New Roman", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtprimary.Location = new Point(127, 319);
            txtprimary.Multiline = true;
            txtprimary.Name = "txtprimary";
            txtprimary.PlaceholderText = "Enter ID";
            txtprimary.Size = new Size(85, 34);
            txtprimary.TabIndex = 33;
            // 
            // txtdepartment
            // 
            txtdepartment.BackColor = Color.LightGray;
            txtdepartment.Font = new Font("Times New Roman", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtdepartment.ForeColor = Color.DimGray;
            txtdepartment.FormattingEnabled = true;
            txtdepartment.Location = new Point(33, 255);
            txtdepartment.Name = "txtdepartment";
            txtdepartment.Size = new Size(179, 31);
            txtdepartment.TabIndex = 34;
            txtdepartment.Text = "Department";
            txtdepartment.SelectedIndexChanged += txtstd_SelectedIndexChanged;
            // 
            // btnupdate
            // 
            btnupdate.BackColor = SystemColors.ActiveCaptionText;
            btnupdate.Font = new Font("Times New Roman", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnupdate.ForeColor = Color.LightGray;
            btnupdate.Location = new Point(281, 388);
            btnupdate.Name = "btnupdate";
            btnupdate.Size = new Size(107, 34);
            btnupdate.TabIndex = 35;
            btnupdate.Text = "Update";
            btnupdate.UseVisualStyleBackColor = false;
            btnupdate.Visible = false;
            btnupdate.Click += txtmodify_Click;
            // 
            // Library1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(800, 450);
            Controls.Add(btnupdate);
            Controls.Add(txtdepartment);
            Controls.Add(txtprimary);
            Controls.Add(button5);
            Controls.Add(dataGridView);
            Controls.Add(label1);
            Controls.Add(txtlibraryfee);
            Controls.Add(button4);
            Controls.Add(btnedit);
            Controls.Add(button1);
            Controls.Add(label2);
            Controls.Add(txtlibraryname);
            Controls.Add(txtlibrarylocation);
            Controls.Add(txtlibraryno);
            Name = "Library1";
            Text = "Schedule1";
            Load += Library1_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button4;
        private Button btnedit;
        private Button button1;
        private Label label2;
        private TextBox txtlibraryname;
        private TextBox txtlibrarylocation;
        private TextBox txtlibraryno;
        private TextBox txtlibraryfee;
        private Label label1;
        private DataGridView dataGridView;
        private Button button5;
        private TextBox txtprimary;
        private ComboBox txtdepartment;
        private Button btnupdate;
    }
}