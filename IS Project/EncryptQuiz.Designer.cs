namespace IS_Project
{
    partial class EncryptQuiz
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
            this.button1 = new System.Windows.Forms.Button();
            this.lblquizno = new System.Windows.Forms.Label();
            this.quiznotb = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(225, 210);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(100, 44);
            this.button1.TabIndex = 0;
            this.button1.Text = "Encrypt Quiz";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // lblquizno
            // 
            this.lblquizno.AutoSize = true;
            this.lblquizno.BackColor = System.Drawing.Color.Transparent;
            this.lblquizno.Location = new System.Drawing.Point(120, 106);
            this.lblquizno.Name = "lblquizno";
            this.lblquizno.Size = new System.Drawing.Size(48, 13);
            this.lblquizno.TabIndex = 1;
            this.lblquizno.Text = "Quiz No:";
            // 
            // quiznotb
            // 
            this.quiznotb.Location = new System.Drawing.Point(225, 99);
            this.quiznotb.Name = "quiznotb";
            this.quiznotb.Size = new System.Drawing.Size(100, 20);
            this.quiznotb.TabIndex = 2;
            // 
            // EncryptQuiz
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::IS_Project.Properties.Resources._4;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(459, 323);
            this.Controls.Add(this.quiznotb);
            this.Controls.Add(this.lblquizno);
            this.Controls.Add(this.button1);
            this.Name = "EncryptQuiz";
            this.Text = "EncryptQuiz";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label lblquizno;
        private System.Windows.Forms.TextBox quiznotb;
    }
}