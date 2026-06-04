namespace databaseproject
{
    partial class Department1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Department1));
            label1 = new Label();
            label2 = new Label();
            txtname = new TextBox();
            txthod = new TextBox();
            txtphone = new TextBox();
            button4 = new Button();
            btnedit = new Button();
            button1 = new Button();
            txtlocation = new TextBox();
            dataGridView = new DataGridView();
            button5 = new Button();
            txtprimary = new TextBox();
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
            label1.Location = new Point(241, 31);
            label1.Name = "label1";
            label1.Size = new Size(301, 36);
            label1.TabIndex = 2;
            label1.Text = "Department Form";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Century", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = SystemColors.ActiveCaptionText;
            label2.Location = new Point(22, 88);
            label2.Name = "label2";
            label2.Size = new Size(158, 25);
            label2.TabIndex = 18;
            label2.Text = "Enter Details";
            // 
            // txtname
            // 
            txtname.BackColor = Color.LightGray;
            txtname.Font = new Font("Times New Roman", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtname.Location = new Point(22, 116);
            txtname.Multiline = true;
            txtname.Name = "txtname";
            txtname.PlaceholderText = "Department Name";
            txtname.Size = new Size(179, 34);
            txtname.TabIndex = 17;
            // 
            // txthod
            // 
            txthod.BackColor = Color.LightGray;
            txthod.Font = new Font("Times New Roman", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txthod.Location = new Point(22, 156);
            txthod.Multiline = true;
            txthod.Name = "txthod";
            txthod.PlaceholderText = "HOD Name";
            txthod.Size = new Size(179, 34);
            txthod.TabIndex = 16;
            // 
            // txtphone
            // 
            txtphone.BackColor = Color.LightGray;
            txtphone.Font = new Font("Times New Roman", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtphone.Location = new Point(22, 196);
            txtphone.Multiline = true;
            txtphone.Name = "txtphone";
            txtphone.PlaceholderText = "Phone";
            txtphone.Size = new Size(179, 34);
            txtphone.TabIndex = 15;
            txtphone.TextChanged += textBox4_TextChanged;
            // 
            // button4
            // 
            button4.BackColor = SystemColors.ActiveCaptionText;
            button4.Font = new Font("Times New Roman", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button4.ForeColor = Color.LightGray;
            button4.Location = new Point(21, 385);
            button4.Name = "button4";
            button4.Size = new Size(107, 34);
            button4.TabIndex = 22;
            button4.Text = "Add";
            button4.UseVisualStyleBackColor = false;
            button4.Click += button4_Click;
            // 
            // btnedit
            // 
            btnedit.BackColor = SystemColors.ActiveCaptionText;
            btnedit.Font = new Font("Times New Roman", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnedit.ForeColor = Color.LightGray;
            btnedit.Location = new Point(269, 385);
            btnedit.Name = "btnedit";
            btnedit.Size = new Size(107, 34);
            btnedit.TabIndex = 20;
            btnedit.Text = "Edit";
            btnedit.UseVisualStyleBackColor = false;
            btnedit.Click += button2_Click;
            // 
            // button1
            // 
            button1.BackColor = SystemColors.ActiveCaptionText;
            button1.Font = new Font("Times New Roman", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button1.ForeColor = Color.LightGray;
            button1.Location = new Point(147, 385);
            button1.Name = "button1";
            button1.Size = new Size(107, 34);
            button1.TabIndex = 19;
            button1.Text = "Delete";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // txtlocation
            // 
            txtlocation.BackColor = Color.LightGray;
            txtlocation.Font = new Font("Times New Roman", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtlocation.Location = new Point(22, 236);
            txtlocation.Multiline = true;
            txtlocation.Name = "txtlocation";
            txtlocation.PlaceholderText = "Location";
            txtlocation.Size = new Size(179, 34);
            txtlocation.TabIndex = 23;
            // 
            // dataGridView
            // 
            dataGridView.BackgroundColor = Color.LightGray;
            dataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView.Location = new Point(241, 116);
            dataGridView.Name = "dataGridView";
            dataGridView.Size = new Size(531, 234);
            dataGridView.TabIndex = 24;
            // 
            // button5
            // 
            button5.BackColor = SystemColors.ActiveCaptionText;
            button5.Font = new Font("Times New Roman", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button5.ForeColor = Color.LightGray;
            button5.Location = new Point(682, 31);
            button5.Name = "button5";
            button5.Size = new Size(90, 33);
            button5.TabIndex = 28;
            button5.Text = "Back";
            button5.UseVisualStyleBackColor = false;
            button5.Click += button5_Click;
            // 
            // txtprimary
            // 
            txtprimary.BackColor = Color.LightGray;
            txtprimary.Font = new Font("Times New Roman", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtprimary.Location = new Point(116, 316);
            txtprimary.Multiline = true;
            txtprimary.Name = "txtprimary";
            txtprimary.PlaceholderText = "Enter ID";
            txtprimary.Size = new Size(85, 34);
            txtprimary.TabIndex = 30;
            // 
            // btnupdate
            // 
            btnupdate.BackColor = SystemColors.ActiveCaptionText;
            btnupdate.Font = new Font("Times New Roman", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnupdate.ForeColor = Color.LightGray;
            btnupdate.Location = new Point(269, 385);
            btnupdate.Name = "btnupdate";
            btnupdate.Size = new Size(107, 34);
            btnupdate.TabIndex = 31;
            btnupdate.Text = "Update";
            btnupdate.UseVisualStyleBackColor = false;
            btnupdate.Visible = false;
            btnupdate.Click += btnupdate_Click;
            // 
            // Department1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(800, 450);
            Controls.Add(btnupdate);
            Controls.Add(txtprimary);
            Controls.Add(button5);
            Controls.Add(dataGridView);
            Controls.Add(txtlocation);
            Controls.Add(button4);
            Controls.Add(btnedit);
            Controls.Add(button1);
            Controls.Add(label2);
            Controls.Add(txtname);
            Controls.Add(txthod);
            Controls.Add(txtphone);
            Controls.Add(label1);
            Name = "Department1";
            Text = "Department1";
            Load += Department1_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox txtname;
        private TextBox txthod;
        private TextBox txtphone;
        private Button button4;
        private Button btnedit;
        private Button button1;
        private TextBox txtlocation;
        private DataGridView dataGridView;
        private Button button5;
        private TextBox txtprimary;
        private Button btnupdate;
    }
}