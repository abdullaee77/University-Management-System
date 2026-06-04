namespace databaseproject
{
    partial class Login1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Login1));
            btninsert = new Button();
            label2 = new Label();
            txtloginusername = new TextBox();
            txtloginpass = new TextBox();
            label1 = new Label();
            SuspendLayout();
            // 
            // btninsert
            // 
            btninsert.BackColor = SystemColors.ActiveCaptionText;
            btninsert.Font = new Font("Times New Roman", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btninsert.ForeColor = Color.LightGray;
            btninsert.Location = new Point(342, 247);
            btninsert.Name = "btninsert";
            btninsert.Size = new Size(115, 37);
            btninsert.TabIndex = 27;
            btninsert.Text = "Login";
            btninsert.UseVisualStyleBackColor = false;
            btninsert.Click += button4_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Century", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = SystemColors.ActiveCaptionText;
            label2.Location = new Point(315, 117);
            label2.Name = "label2";
            label2.Size = new Size(158, 25);
            label2.TabIndex = 23;
            label2.Text = "Enter Details";
            // 
            // txtloginusername
            // 
            txtloginusername.BackColor = Color.LightGray;
            txtloginusername.Font = new Font("Times New Roman", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtloginusername.Location = new Point(300, 155);
            txtloginusername.Multiline = true;
            txtloginusername.Name = "txtloginusername";
            txtloginusername.PlaceholderText = "Username";
            txtloginusername.Size = new Size(201, 34);
            txtloginusername.TabIndex = 22;
            txtloginusername.TextChanged += txtloginusername_TextChanged;
            // 
            // txtloginpass
            // 
            txtloginpass.BackColor = Color.LightGray;
            txtloginpass.Font = new Font("Times New Roman", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtloginpass.Location = new Point(300, 195);
            txtloginpass.Multiline = true;
            txtloginpass.Name = "txtloginpass";
            txtloginpass.PlaceholderText = "Password";
            txtloginpass.Size = new Size(201, 34);
            txtloginpass.TabIndex = 21;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Lucida Handwriting", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ActiveCaptionText;
            label1.Location = new Point(342, 40);
            label1.Name = "label1";
            label1.Size = new Size(108, 36);
            label1.TabIndex = 17;
            label1.Text = "Login";
            label1.Click += label1_Click;
            // 
            // Login1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(800, 450);
            Controls.Add(btninsert);
            Controls.Add(label2);
            Controls.Add(txtloginusername);
            Controls.Add(txtloginpass);
            Controls.Add(label1);
            Name = "Login1";
            Text = "Classroom1";
            Load += Login1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btninsert;
        private Label label2;
        private TextBox txtloginusername;
        private TextBox txtloginpass;
        private Label label1;
    }
}