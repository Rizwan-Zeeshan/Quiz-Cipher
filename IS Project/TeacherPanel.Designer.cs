namespace IS_Project
{
    partial class TeacherPanel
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
            this.cquizbtn = new System.Windows.Forms.Button();
            this.cancelquizbtn = new System.Windows.Forms.Button();
            this.encryptbtn = new System.Windows.Forms.Button();
            this.checkrequesttb = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // cquizbtn
            // 
            this.cquizbtn.Location = new System.Drawing.Point(127, 92);
            this.cquizbtn.Name = "cquizbtn";
            this.cquizbtn.Size = new System.Drawing.Size(101, 49);
            this.cquizbtn.TabIndex = 0;
            this.cquizbtn.Text = "Create Quiz";
            this.cquizbtn.UseVisualStyleBackColor = true;
            this.cquizbtn.Click += new System.EventHandler(this.cquizbtn_Click);
            // 
            // cancelquizbtn
            // 
            this.cancelquizbtn.Location = new System.Drawing.Point(309, 92);
            this.cancelquizbtn.Name = "cancelquizbtn";
            this.cancelquizbtn.Size = new System.Drawing.Size(105, 49);
            this.cancelquizbtn.TabIndex = 2;
            this.cancelquizbtn.Text = "Discard Quiz";
            this.cancelquizbtn.UseVisualStyleBackColor = true;
            this.cancelquizbtn.Click += new System.EventHandler(this.cancelquizbtn_Click);
            // 
            // encryptbtn
            // 
            this.encryptbtn.Location = new System.Drawing.Point(127, 192);
            this.encryptbtn.Name = "encryptbtn";
            this.encryptbtn.Size = new System.Drawing.Size(101, 48);
            this.encryptbtn.TabIndex = 3;
            this.encryptbtn.Text = "Encrypt Quiz";
            this.encryptbtn.UseVisualStyleBackColor = true;
            this.encryptbtn.Click += new System.EventHandler(this.encryptbtn_Click);
            // 
            // checkrequesttb
            // 
            this.checkrequesttb.Location = new System.Drawing.Point(309, 192);
            this.checkrequesttb.Name = "checkrequesttb";
            this.checkrequesttb.Size = new System.Drawing.Size(105, 48);
            this.checkrequesttb.TabIndex = 4;
            this.checkrequesttb.Text = "Check Request";
            this.checkrequesttb.UseVisualStyleBackColor = true;
            this.checkrequesttb.Click += new System.EventHandler(this.checkrequesttb_Click);
            // 
            // TeacherPanel
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::IS_Project.Properties.Resources._3;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(532, 325);
            this.Controls.Add(this.checkrequesttb);
            this.Controls.Add(this.encryptbtn);
            this.Controls.Add(this.cancelquizbtn);
            this.Controls.Add(this.cquizbtn);
            this.Name = "TeacherPanel";
            this.Text = "TeacherPanel";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button cquizbtn;
        private System.Windows.Forms.Button cancelquizbtn;
        private System.Windows.Forms.Button encryptbtn;
        private System.Windows.Forms.Button checkrequesttb;
    }
}