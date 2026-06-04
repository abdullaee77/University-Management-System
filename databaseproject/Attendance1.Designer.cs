namespace databaseproject
{
    partial class Attendance1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Attendance1));
            txtprimary = new TextBox();
            button5 = new Button();
            dataGridView = new DataGridView();
            txtstatus = new TextBox();
            button4 = new Button();
            btnedit = new Button();
            button1 = new Button();
            label2 = new Label();
            txtdate = new TextBox();
            label1 = new Label();
            txtstudentid = new ComboBox();
            txtcourse = new ComboBox();
            btnupdate = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView).BeginInit();
            SuspendLayout();
            // 
            // txtprimary
            // 
            txtprimary.BackColor = Color.LightGray;
            txtprimary.Font = new Font("Times New Roman", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtprimary.Location = new Point(120, 316);
            txtprimary.Multiline = true;
            txtprimary.Name = "txtprimary";
            txtprimary.PlaceholderText = "Enter ID";
            txtprimary.Size = new Size(85, 34);
            txtprimary.TabIndex = 43;
            // 
            // button5
            // 
            button5.BackColor = SystemColors.ActiveCaptionText;
            button5.Font = new Font("Times New Roman", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button5.ForeColor = Color.LightGray;
            button5.Location = new Point(686, 31);
            button5.Name = "button5";
            button5.Size = new Size(90, 33);
            button5.TabIndex = 42;
            button5.Text = "Back";
            button5.UseVisualStyleBackColor = false;
            button5.Click += button5_Click;
            // 
            // dataGridView
            // 
            dataGridView.BackgroundColor = Color.LightGray;
            dataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView.Location = new Point(245, 116);
            dataGridView.Name = "dataGridView";
            dataGridView.Size = new Size(531, 234);
            dataGridView.TabIndex = 41;
            // 
            // txtstatus
            // 
            txtstatus.BackColor = Color.LightGray;
            txtstatus.Font = new Font("Times New Roman", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtstatus.Location = new Point(26, 236);
            txtstatus.Multiline = true;
            txtstatus.Name = "txtstatus";
            txtstatus.PlaceholderText = "Status";
            txtstatus.Size = new Size(179, 34);
            txtstatus.TabIndex = 40;
            // 
            // button4
            // 
            button4.BackColor = SystemColors.ActiveCaptionText;
            button4.Font = new Font("Times New Roman", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button4.ForeColor = Color.LightGray;
            button4.Location = new Point(25, 385);
            button4.Name = "button4";
            button4.Size = new Size(107, 34);
            button4.TabIndex = 39;
            button4.Text = "Add";
            button4.UseVisualStyleBackColor = false;
            button4.Click += button4_Click;
            // 
            // btnedit
            // 
            btnedit.BackColor = SystemColors.ActiveCaptionText;
            btnedit.Font = new Font("Times New Roman", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnedit.ForeColor = Color.LightGray;
            btnedit.Location = new Point(273, 385);
            btnedit.Name = "btnedit";
            btnedit.Size = new Size(107, 34);
            btnedit.TabIndex = 37;
            btnedit.Text = "Edit";
            btnedit.UseVisualStyleBackColor = false;
            btnedit.Click += btnedit_Click;
            // 
            // button1
            // 
            button1.BackColor = SystemColors.ActiveCaptionText;
            button1.Font = new Font("Times New Roman", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button1.ForeColor = Color.LightGray;
            button1.Location = new Point(149, 385);
            button1.Name = "button1";
            button1.Size = new Size(107, 34);
            button1.TabIndex = 36;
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
            label2.Location = new Point(26, 88);
            label2.Name = "label2";
            label2.Size = new Size(158, 25);
            label2.TabIndex = 35;
            label2.Text = "Enter Details";
            // 
            // txtdate
            // 
            txtdate.BackColor = Color.LightGray;
            txtdate.Font = new Font("Times New Roman", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtdate.Location = new Point(26, 196);
            txtdate.Multiline = true;
            txtdate.Name = "txtdate";
            txtdate.PlaceholderText = "Attendance date";
            txtdate.Size = new Size(179, 34);
            txtdate.TabIndex = 32;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Lucida Handwriting", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ActiveCaptionText;
            label1.Location = new Point(245, 31);
            label1.Name = "label1";
            label1.Size = new Size(296, 36);
            label1.TabIndex = 31;
            label1.Text = "Attendance Form";
            label1.Click += label1_Click;
            // 
            // txtstudentid
            // 
            txtstudentid.BackColor = Color.LightGray;
            txtstudentid.Font = new Font("Times New Roman", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtstudentid.ForeColor = Color.DimGray;
            txtstudentid.FormattingEnabled = true;
            txtstudentid.Location = new Point(26, 122);
            txtstudentid.Name = "txtstudentid";
            txtstudentid.Size = new Size(179, 31);
            txtstudentid.TabIndex = 45;
            txtstudentid.Text = "Student";
            txtstudentid.SelectedIndexChanged += txtstudentid_SelectedIndexChanged;
            // 
            // txtcourse
            // 
            txtcourse.BackColor = Color.LightGray;
            txtcourse.Font = new Font("Times New Roman", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtcourse.ForeColor = Color.DimGray;
            txtcourse.FormattingEnabled = true;
            txtcourse.Location = new Point(25, 159);
            txtcourse.Name = "txtcourse";
            txtcourse.Size = new Size(179, 31);
            txtcourse.TabIndex = 46;
            txtcourse.Text = "Course";
            txtcourse.SelectedIndexChanged += txtcourse_SelectedIndexChanged;
            // 
            // btnupdate
            // 
            btnupdate.BackColor = SystemColors.ActiveCaptionText;
            btnupdate.Font = new Font("Times New Roman", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnupdate.ForeColor = Color.LightGray;
            btnupdate.Location = new Point(273, 385);
            btnupdate.Name = "btnupdate";
            btnupdate.Size = new Size(107, 34);
            btnupdate.TabIndex = 47;
            btnupdate.Text = "Update";
            btnupdate.UseVisualStyleBackColor = false;
            btnupdate.Visible = false;
            btnupdate.Click += btnupdate_Click;
            // 
            // Attendance1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(800, 450);
            Controls.Add(btnupdate);
            Controls.Add(txtcourse);
            Controls.Add(txtstudentid);
            Controls.Add(txtprimary);
            Controls.Add(button5);
            Controls.Add(dataGridView);
            Controls.Add(txtstatus);
            Controls.Add(button4);
            Controls.Add(btnedit);
            Controls.Add(button1);
            Controls.Add(label2);
            Controls.Add(txtdate);
            Controls.Add(label1);
            Name = "Attendance1";
            Text = "Attendance1";
            Load += Attendance1_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtprimary;
        private Button button5;
        private DataGridView dataGridView;
        private TextBox txtstatus;
        private Button button4;
        private Button btnedit;
        private Button button1;
        private Label label2;
      
       
        private TextBox txtdate;
        private Label label1;
     
        private ComboBox txtstudentid;
        private ComboBox txtcourse;
        private Button btnupdate;
    }
}