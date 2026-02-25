namespace IS_Project
{
    partial class addTeacher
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
            this.passwordtb = new System.Windows.Forms.TextBox();
            this.usernametb = new System.Windows.Forms.TextBox();
            this.addbtn = new System.Windows.Forms.Button();
            this.lblrole = new System.Windows.Forms.Label();
            this.studentrb = new System.Windows.Forms.RadioButton();
            this.teacherrb = new System.Windows.Forms.RadioButton();
            this.adminrb = new System.Windows.Forms.RadioButton();
            this.lblpassword = new System.Windows.Forms.Label();
            this.lblusername = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // passwordtb
            // 
            this.passwordtb.Location = new System.Drawing.Point(173, 124);
            this.passwordtb.Name = "passwordtb";
            this.passwordtb.Size = new System.Drawing.Size(100, 20);
            this.passwordtb.TabIndex = 35;
            // 
            // usernametb
            // 
            this.usernametb.Location = new System.Drawing.Point(173, 64);
            this.usernametb.Name = "usernametb";
            this.usernametb.Size = new System.Drawing.Size(100, 20);
            this.usernametb.TabIndex = 34;
            // 
            // addbtn
            // 
            this.addbtn.Location = new System.Drawing.Point(173, 246);
            this.addbtn.Name = "addbtn";
            this.addbtn.Size = new System.Drawing.Size(100, 38);
            this.addbtn.TabIndex = 33;
            this.addbtn.Text = "Add Teacher";
            this.addbtn.UseVisualStyleBackColor = true;
            this.addbtn.Click += new System.EventHandler(this.addbtn_Click);
            // 
            // lblrole
            // 
            this.lblrole.AutoSize = true;
            this.lblrole.BackColor = System.Drawing.Color.Transparent;
            this.lblrole.Location = new System.Drawing.Point(55, 186);
            this.lblrole.Name = "lblrole";
            this.lblrole.Size = new System.Drawing.Size(29, 13);
            this.lblrole.TabIndex = 32;
            this.lblrole.Text = "Role";
            // 
            // studentrb
            // 
            this.studentrb.AutoSize = true;
            this.studentrb.BackColor = System.Drawing.Color.Transparent;
            this.studentrb.Location = new System.Drawing.Point(329, 184);
            this.studentrb.Name = "studentrb";
            this.studentrb.Size = new System.Drawing.Size(62, 17);
            this.studentrb.TabIndex = 31;
            this.studentrb.TabStop = true;
            this.studentrb.Text = "Student";
            this.studentrb.UseVisualStyleBackColor = false;
            // 
            // teacherrb
            // 
            this.teacherrb.AutoSize = true;
            this.teacherrb.BackColor = System.Drawing.Color.Transparent;
            this.teacherrb.Location = new System.Drawing.Point(246, 184);
            this.teacherrb.Name = "teacherrb";
            this.teacherrb.Size = new System.Drawing.Size(65, 17);
            this.teacherrb.TabIndex = 30;
            this.teacherrb.TabStop = true;
            this.teacherrb.Text = "Teacher";
            this.teacherrb.UseVisualStyleBackColor = false;
            // 
            // adminrb
            // 
            this.adminrb.AutoSize = true;
            this.adminrb.BackColor = System.Drawing.Color.Transparent;
            this.adminrb.Location = new System.Drawing.Point(173, 184);
            this.adminrb.Name = "adminrb";
            this.adminrb.Size = new System.Drawing.Size(54, 17);
            this.adminrb.TabIndex = 29;
            this.adminrb.TabStop = true;
            this.adminrb.Text = "Admin";
            this.adminrb.UseVisualStyleBackColor = false;
            // 
            // lblpassword
            // 
            this.lblpassword.AutoSize = true;
            this.lblpassword.BackColor = System.Drawing.Color.Transparent;
            this.lblpassword.Location = new System.Drawing.Point(57, 127);
            this.lblpassword.Name = "lblpassword";
            this.lblpassword.Size = new System.Drawing.Size(53, 13);
            this.lblpassword.TabIndex = 28;
            this.lblpassword.Text = "Password";
            // 
            // lblusername
            // 
            this.lblusername.AutoSize = true;
            this.lblusername.BackColor = System.Drawing.Color.Transparent;
            this.lblusername.Location = new System.Drawing.Point(55, 64);
            this.lblusername.Name = "lblusername";
            this.lblusername.Size = new System.Drawing.Size(55, 13);
            this.lblusername.TabIndex = 27;
            this.lblusername.Text = "Username";
            // 
            // addTeacher
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::IS_Project.Properties.Resources.organic_white_backgroun_1199_324;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(447, 349);
            this.Controls.Add(this.passwordtb);
            this.Controls.Add(this.usernametb);
            this.Controls.Add(this.addbtn);
            this.Controls.Add(this.lblrole);
            this.Controls.Add(this.studentrb);
            this.Controls.Add(this.teacherrb);
            this.Controls.Add(this.adminrb);
            this.Controls.Add(this.lblpassword);
            this.Controls.Add(this.lblusername);
            this.Name = "addTeacher";
            this.Text = "addTeacher";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox passwordtb;
        private System.Windows.Forms.TextBox usernametb;
        private System.Windows.Forms.Button addbtn;
        private System.Windows.Forms.Label lblrole;
        private System.Windows.Forms.RadioButton studentrb;
        private System.Windows.Forms.RadioButton teacherrb;
        private System.Windows.Forms.RadioButton adminrb;
        private System.Windows.Forms.Label lblpassword;
        private System.Windows.Forms.Label lblusername;
    }
}