namespace IS_Project
{
    partial class Signup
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
            this.signupbtn = new System.Windows.Forms.Button();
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
            this.passwordtb.Location = new System.Drawing.Point(196, 126);
            this.passwordtb.Name = "passwordtb";
            this.passwordtb.Size = new System.Drawing.Size(100, 20);
            this.passwordtb.TabIndex = 17;
            // 
            // usernametb
            // 
            this.usernametb.Location = new System.Drawing.Point(196, 66);
            this.usernametb.Name = "usernametb";
            this.usernametb.Size = new System.Drawing.Size(100, 20);
            this.usernametb.TabIndex = 16;
            // 
            // signupbtn
            // 
            this.signupbtn.BackColor = System.Drawing.Color.Transparent;
            this.signupbtn.Location = new System.Drawing.Point(196, 248);
            this.signupbtn.Name = "signupbtn";
            this.signupbtn.Size = new System.Drawing.Size(100, 38);
            this.signupbtn.TabIndex = 15;
            this.signupbtn.Text = "Sign Up";
            this.signupbtn.UseVisualStyleBackColor = false;
            this.signupbtn.Click += new System.EventHandler(this.signupbtn_Click);
            // 
            // lblrole
            // 
            this.lblrole.AutoSize = true;
            this.lblrole.BackColor = System.Drawing.Color.Transparent;
            this.lblrole.Location = new System.Drawing.Point(78, 188);
            this.lblrole.Name = "lblrole";
            this.lblrole.Size = new System.Drawing.Size(29, 13);
            this.lblrole.TabIndex = 14;
            this.lblrole.Text = "Role";
            // 
            // studentrb
            // 
            this.studentrb.AutoSize = true;
            this.studentrb.BackColor = System.Drawing.Color.Transparent;
            this.studentrb.Location = new System.Drawing.Point(352, 186);
            this.studentrb.Name = "studentrb";
            this.studentrb.Size = new System.Drawing.Size(62, 17);
            this.studentrb.TabIndex = 13;
            this.studentrb.TabStop = true;
            this.studentrb.Text = "Student";
            this.studentrb.UseVisualStyleBackColor = false;
            // 
            // teacherrb
            // 
            this.teacherrb.AutoSize = true;
            this.teacherrb.BackColor = System.Drawing.Color.Transparent;
            this.teacherrb.Location = new System.Drawing.Point(269, 186);
            this.teacherrb.Name = "teacherrb";
            this.teacherrb.Size = new System.Drawing.Size(65, 17);
            this.teacherrb.TabIndex = 12;
            this.teacherrb.TabStop = true;
            this.teacherrb.Text = "Teacher";
            this.teacherrb.UseVisualStyleBackColor = false;
            // 
            // adminrb
            // 
            this.adminrb.AutoSize = true;
            this.adminrb.BackColor = System.Drawing.Color.Transparent;
            this.adminrb.Location = new System.Drawing.Point(196, 186);
            this.adminrb.Name = "adminrb";
            this.adminrb.Size = new System.Drawing.Size(54, 17);
            this.adminrb.TabIndex = 11;
            this.adminrb.TabStop = true;
            this.adminrb.Text = "Admin";
            this.adminrb.UseVisualStyleBackColor = false;
            // 
            // lblpassword
            // 
            this.lblpassword.AutoSize = true;
            this.lblpassword.BackColor = System.Drawing.Color.Transparent;
            this.lblpassword.Location = new System.Drawing.Point(80, 129);
            this.lblpassword.Name = "lblpassword";
            this.lblpassword.Size = new System.Drawing.Size(53, 13);
            this.lblpassword.TabIndex = 10;
            this.lblpassword.Text = "Password";
            // 
            // lblusername
            // 
            this.lblusername.AutoSize = true;
            this.lblusername.BackColor = System.Drawing.Color.Transparent;
            this.lblusername.Location = new System.Drawing.Point(78, 66);
            this.lblusername.Name = "lblusername";
            this.lblusername.Size = new System.Drawing.Size(55, 13);
            this.lblusername.TabIndex = 9;
            this.lblusername.Text = "Username";
            // 
            // Signup
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::IS_Project.Properties.Resources.pastel_pink_bokeh_lights_53876_88672;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(493, 352);
            this.Controls.Add(this.passwordtb);
            this.Controls.Add(this.usernametb);
            this.Controls.Add(this.signupbtn);
            this.Controls.Add(this.lblrole);
            this.Controls.Add(this.studentrb);
            this.Controls.Add(this.teacherrb);
            this.Controls.Add(this.adminrb);
            this.Controls.Add(this.lblpassword);
            this.Controls.Add(this.lblusername);
            this.Name = "Signup";
            this.Text = "Sign Up";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox passwordtb;
        private System.Windows.Forms.TextBox usernametb;
        private System.Windows.Forms.Button signupbtn;
        private System.Windows.Forms.Label lblrole;
        private System.Windows.Forms.RadioButton studentrb;
        private System.Windows.Forms.RadioButton teacherrb;
        private System.Windows.Forms.RadioButton adminrb;
        private System.Windows.Forms.Label lblpassword;
        private System.Windows.Forms.Label lblusername;
    }
}