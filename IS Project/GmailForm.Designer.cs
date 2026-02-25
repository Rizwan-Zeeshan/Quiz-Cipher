namespace IS_Project
{
    partial class GmailForm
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
            this.lblemail = new System.Windows.Forms.Label();
            this.gmailtb = new System.Windows.Forms.TextBox();
            this.otptb = new System.Windows.Forms.TextBox();
            this.lblotp = new System.Windows.Forms.Label();
            this.loginbtn = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lblemail
            // 
            this.lblemail.AutoSize = true;
            this.lblemail.BackColor = System.Drawing.Color.Transparent;
            this.lblemail.Location = new System.Drawing.Point(81, 114);
            this.lblemail.Name = "lblemail";
            this.lblemail.Size = new System.Drawing.Size(33, 13);
            this.lblemail.TabIndex = 0;
            this.lblemail.Text = "Gmail";
            // 
            // gmailtb
            // 
            this.gmailtb.Location = new System.Drawing.Point(181, 114);
            this.gmailtb.Name = "gmailtb";
            this.gmailtb.Size = new System.Drawing.Size(100, 20);
            this.gmailtb.TabIndex = 1;
            this.gmailtb.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // otptb
            // 
            this.otptb.Location = new System.Drawing.Point(181, 158);
            this.otptb.Name = "otptb";
            this.otptb.Size = new System.Drawing.Size(100, 20);
            this.otptb.TabIndex = 2;
            // 
            // lblotp
            // 
            this.lblotp.AutoSize = true;
            this.lblotp.BackColor = System.Drawing.Color.Transparent;
            this.lblotp.Location = new System.Drawing.Point(81, 165);
            this.lblotp.Name = "lblotp";
            this.lblotp.Size = new System.Drawing.Size(29, 13);
            this.lblotp.TabIndex = 3;
            this.lblotp.Text = "OTP";
            // 
            // loginbtn
            // 
            this.loginbtn.Location = new System.Drawing.Point(181, 210);
            this.loginbtn.Name = "loginbtn";
            this.loginbtn.Size = new System.Drawing.Size(100, 47);
            this.loginbtn.TabIndex = 4;
            this.loginbtn.Text = "Login";
            this.loginbtn.UseVisualStyleBackColor = true;
            this.loginbtn.Click += new System.EventHandler(this.loginbtn_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Showcard Gothic", 15.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(79, 43);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(236, 27);
            this.label1.TabIndex = 5;
            this.label1.Text = "Gmail Verification";
            // 
            // GmailForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::IS_Project.Properties.Resources.soft_pastel_bokeh_for_a_gentle_and_dreamy_feel_bokeh_abstract_background_modern_abstract_backdrop_photo;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(424, 288);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.loginbtn);
            this.Controls.Add(this.lblotp);
            this.Controls.Add(this.otptb);
            this.Controls.Add(this.gmailtb);
            this.Controls.Add(this.lblemail);
            this.Name = "GmailForm";
            this.Text = "GmailForm";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblemail;
        private System.Windows.Forms.TextBox gmailtb;
        private System.Windows.Forms.TextBox otptb;
        private System.Windows.Forms.Label lblotp;
        private System.Windows.Forms.Button loginbtn;
        private System.Windows.Forms.Label label1;
    }
}