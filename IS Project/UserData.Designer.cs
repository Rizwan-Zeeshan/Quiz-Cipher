namespace IS_Project
{
    partial class UserData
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
            this.addstudentbtn = new System.Windows.Forms.Button();
            this.removestudentbtn = new System.Windows.Forms.Button();
            this.displaystudentbtn = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // addstudentbtn
            // 
            this.addstudentbtn.Location = new System.Drawing.Point(84, 126);
            this.addstudentbtn.Name = "addstudentbtn";
            this.addstudentbtn.Size = new System.Drawing.Size(97, 44);
            this.addstudentbtn.TabIndex = 0;
            this.addstudentbtn.Text = "Add Student";
            this.addstudentbtn.UseVisualStyleBackColor = true;
            this.addstudentbtn.Click += new System.EventHandler(this.addstudentbtn_Click);
            // 
            // removestudentbtn
            // 
            this.removestudentbtn.Location = new System.Drawing.Point(220, 126);
            this.removestudentbtn.Name = "removestudentbtn";
            this.removestudentbtn.Size = new System.Drawing.Size(104, 44);
            this.removestudentbtn.TabIndex = 1;
            this.removestudentbtn.Text = "Remove Student";
            this.removestudentbtn.UseVisualStyleBackColor = true;
            this.removestudentbtn.Click += new System.EventHandler(this.removestudentbtn_Click);
            // 
            // displaystudentbtn
            // 
            this.displaystudentbtn.Location = new System.Drawing.Point(367, 126);
            this.displaystudentbtn.Name = "displaystudentbtn";
            this.displaystudentbtn.Size = new System.Drawing.Size(98, 44);
            this.displaystudentbtn.TabIndex = 2;
            this.displaystudentbtn.Text = "Display Users";
            this.displaystudentbtn.UseVisualStyleBackColor = true;
            this.displaystudentbtn.Click += new System.EventHandler(this.displaystudentbtn_Click);
            // 
            // UserData
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::IS_Project.Properties.Resources.images__1_;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(533, 311);
            this.Controls.Add(this.displaystudentbtn);
            this.Controls.Add(this.removestudentbtn);
            this.Controls.Add(this.addstudentbtn);
            this.Name = "UserData";
            this.Text = "UserData";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button addstudentbtn;
        private System.Windows.Forms.Button removestudentbtn;
        private System.Windows.Forms.Button displaystudentbtn;
    }
}