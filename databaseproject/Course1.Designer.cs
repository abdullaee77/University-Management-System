namespace databaseproject
{
    partial class Course1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Course1));
            button4 = new Button();
            btnedit = new Button();
            button1 = new Button();
            label2 = new Label();
            txtcoursename = new TextBox();
            txtcoursehours = new TextBox();
            txtcourseduration = new TextBox();
            label1 = new Label();
            dataGridView = new DataGridView();
            button5 = new Button();
            txtprimary = new TextBox();
            txtcoursedepartment = new ComboBox();
            btnupdate = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView).BeginInit();
            SuspendLayout();
            // 
            // button4
            // 
            button4.BackColor = SystemColors.ActiveCaptionText;
            button4.Font = new Font("Times New Roman", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button4.ForeColor = Color.LightGray;
            button4.Location = new Point(24, 386);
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
            btnedit.Location = new Point(272, 386);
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
            button1.Location = new Point(148, 386);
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
            label2.Location = new Point(24, 89);
            label2.Name = "label2";
            label2.Size = new Size(158, 25);
            label2.TabIndex = 23;
            label2.Text = "Enter Details";
            // 
            // txtcoursename
            // 
            txtcoursename.BackColor = Color.LightGray;
            txtcoursename.Font = new Font("Times New Roman", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtcoursename.Location = new Point(24, 117);
            txtcoursename.Multiline = true;
            txtcoursename.Name = "txtcoursename";
            txtcoursename.PlaceholderText = "Course Name";
            txtcoursename.Size = new Size(179, 34);
            txtcoursename.TabIndex = 22;
            // 
            // txtcoursehours
            // 
            txtcoursehours.BackColor = Color.LightGray;
            txtcoursehours.Font = new Font("Times New Roman", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtcoursehours.Location = new Point(24, 157);
            txtcoursehours.Multiline = true;
            txtcoursehours.Name = "txtcoursehours";
            txtcoursehours.PlaceholderText = "Credit Hours";
            txtcoursehours.Size = new Size(179, 34);
            txtcoursehours.TabIndex = 21;
            // 
            // txtcourseduration
            // 
            txtcourseduration.BackColor = Color.LightGray;
            txtcourseduration.Font = new Font("Times New Roman", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtcourseduration.Location = new Point(24, 237);
            txtcourseduration.Multiline = true;
            txtcourseduration.Name = "txtcourseduration";
            txtcourseduration.PlaceholderText = "Course Duration";
            txtcourseduration.Size = new Size(179, 34);
            txtcourseduration.TabIndex = 19;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Lucida Handwriting", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ActiveCaptionText;
            label1.Location = new Point(238, 36);
            label1.Name = "label1";
            label1.RightToLeft = RightToLeft.No;
            label1.Size = new Size(312, 36);
            label1.TabIndex = 17;
            label1.Text = "Course Entry Form";
            // 
            // dataGridView
            // 
            dataGridView.BackgroundColor = Color.LightGray;
            dataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView.Location = new Point(247, 117);
            dataGridView.Name = "dataGridView";
            dataGridView.Size = new Size(531, 234);
            dataGridView.TabIndex = 29;
            // 
            // button5
            // 
            button5.BackColor = SystemColors.ActiveCaptionText;
            button5.Font = new Font("Times New Roman", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button5.ForeColor = Color.LightGray;
            button5.Location = new Point(688, 36);
            button5.Name = "button5";
            button5.Size = new Size(90, 33);
            button5.TabIndex = 30;
            button5.Text = "Back";
            button5.UseVisualStyleBackColor = false;
            button5.Click += button5_Click;
            // 
            // txtprimary
            // 
            txtprimary.BackColor = Color.LightGray;
            txtprimary.Font = new Font("Times New Roman", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtprimary.Location = new Point(118, 317);
            txtprimary.Multiline = true;
            txtprimary.Name = "txtprimary";
            txtprimary.PlaceholderText = "Enter ID";
            txtprimary.Size = new Size(85, 34);
            txtprimary.TabIndex = 31;
            // 
            // txtcoursedepartment
            // 
            txtcoursedepartment.BackColor = Color.LightGray;
            txtcoursedepartment.Font = new Font("Times New Roman", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtcoursedepartment.ForeColor = Color.DimGray;
            txtcoursedepartment.FormattingEnabled = true;
            txtcoursedepartment.Location = new Point(24, 200);
            txtcoursedepartment.Name = "txtcoursedepartment";
            txtcoursedepartment.Size = new Size(179, 31);
            txtcoursedepartment.TabIndex = 37;
            txtcoursedepartment.Text = "Department";
            txtcoursedepartment.SelectedIndexChanged += txtdepartment_SelectedIndexChanged;
            // 
            // btnupdate
            // 
            btnupdate.BackColor = SystemColors.ActiveCaptionText;
            btnupdate.Font = new Font("Times New Roman", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnupdate.ForeColor = Color.LightGray;
            btnupdate.Location = new Point(272, 386);
            btnupdate.Name = "btnupdate";
            btnupdate.Size = new Size(107, 34);
            btnupdate.TabIndex = 38;
            btnupdate.Text = "Update";
            btnupdate.UseVisualStyleBackColor = false;
            btnupdate.Visible = false;
            btnupdate.Click += btnupdate_Click;
            // 
            // Course1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(800, 450);
            Controls.Add(btnupdate);
            Controls.Add(txtcoursedepartment);
            Controls.Add(txtprimary);
            Controls.Add(button5);
            Controls.Add(dataGridView);
            Controls.Add(button4);
            Controls.Add(btnedit);
            Controls.Add(button1);
            Controls.Add(label2);
            Controls.Add(txtcoursename);
            Controls.Add(txtcoursehours);
            Controls.Add(txtcourseduration);
            Controls.Add(label1);
            Name = "Course1";
            Text = "Course1";
            Load += Course1_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button4;
        private Button btnedit;
        private Button button1;
        private Label label2;
        private TextBox txtcoursename;
        private TextBox txtcoursehours;
        private TextBox txtcourseduration;
        private Label label1;
        private DataGridView dataGridView;
        private Button button5;
        private TextBox txtprimary;
        private ComboBox txtcoursedepartment;
        private Button btnupdate;
    }
}