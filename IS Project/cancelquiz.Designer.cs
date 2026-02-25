namespace IS_Project
{
    partial class cancelquiz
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
            this.lblquizno = new System.Windows.Forms.Label();
            this.quiznotb = new System.Windows.Forms.TextBox();
            this.cancelbtn = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblquizno
            // 
            this.lblquizno.AutoSize = true;
            this.lblquizno.BackColor = System.Drawing.Color.Transparent;
            this.lblquizno.Location = new System.Drawing.Point(112, 89);
            this.lblquizno.Name = "lblquizno";
            this.lblquizno.Size = new System.Drawing.Size(41, 13);
            this.lblquizno.TabIndex = 0;
            this.lblquizno.Text = "Quiz #:";
            // 
            // quiznotb
            // 
            this.quiznotb.Location = new System.Drawing.Point(207, 86);
            this.quiznotb.Name = "quiznotb";
            this.quiznotb.Size = new System.Drawing.Size(100, 20);
            this.quiznotb.TabIndex = 1;
            // 
            // cancelbtn
            // 
            this.cancelbtn.Location = new System.Drawing.Point(207, 180);
            this.cancelbtn.Name = "cancelbtn";
            this.cancelbtn.Size = new System.Drawing.Size(100, 56);
            this.cancelbtn.TabIndex = 2;
            this.cancelbtn.Text = "Discard Quiz";
            this.cancelbtn.UseVisualStyleBackColor = true;
            this.cancelbtn.Click += new System.EventHandler(this.cancelbtn_Click);
            // 
            // cancelquiz
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::IS_Project.Properties.Resources._5;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(446, 308);
            this.Controls.Add(this.cancelbtn);
            this.Controls.Add(this.quiznotb);
            this.Controls.Add(this.lblquizno);
            this.Name = "cancelquiz";
            this.Text = "cancelquiz";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblquizno;
        private System.Windows.Forms.TextBox quiznotb;
        private System.Windows.Forms.Button cancelbtn;
    }
}