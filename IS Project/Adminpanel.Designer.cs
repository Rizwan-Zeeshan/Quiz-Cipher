namespace IS_Project
{
    partial class Adminpanel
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
            this.usersbtn = new System.Windows.Forms.Button();
            this.quizbtn = new System.Windows.Forms.Button();
            this.addteacherbtn = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // usersbtn
            // 
            this.usersbtn.Location = new System.Drawing.Point(77, 117);
            this.usersbtn.Name = "usersbtn";
            this.usersbtn.Size = new System.Drawing.Size(103, 53);
            this.usersbtn.TabIndex = 0;
            this.usersbtn.Text = "Monitoring Users";
            this.usersbtn.UseVisualStyleBackColor = true;
            this.usersbtn.Click += new System.EventHandler(this.usersbtn_Click);
            // 
            // quizbtn
            // 
            this.quizbtn.Location = new System.Drawing.Point(220, 118);
            this.quizbtn.Name = "quizbtn";
            this.quizbtn.Size = new System.Drawing.Size(103, 52);
            this.quizbtn.TabIndex = 1;
            this.quizbtn.Text = "Quiz Performance";
            this.quizbtn.UseVisualStyleBackColor = true;
            this.quizbtn.Click += new System.EventHandler(this.quizbtn_Click);
            // 
            // addteacherbtn
            // 
            this.addteacherbtn.Location = new System.Drawing.Point(372, 118);
            this.addteacherbtn.Name = "addteacherbtn";
            this.addteacherbtn.Size = new System.Drawing.Size(101, 53);
            this.addteacherbtn.TabIndex = 2;
            this.addteacherbtn.Text = "Add Faculty";
            this.addteacherbtn.UseVisualStyleBackColor = true;
            this.addteacherbtn.Click += new System.EventHandler(this.securitybtn_Click);
            // 
            // Adminpanel
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::IS_Project.Properties.Resources.czNmcy1wcml2YXRlL3Jhd3BpeGVsX2ltYWdlcy93ZWJzaXRlX2NvbnRlbnQvbHIvdjk2MC1uaW5nLTMwLmpwZw1;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(545, 313);
            this.Controls.Add(this.addteacherbtn);
            this.Controls.Add(this.quizbtn);
            this.Controls.Add(this.usersbtn);
            this.Name = "Adminpanel";
            this.Text = "AdminPanel";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button usersbtn;
        private System.Windows.Forms.Button quizbtn;
        private System.Windows.Forms.Button addteacherbtn;
    }
}