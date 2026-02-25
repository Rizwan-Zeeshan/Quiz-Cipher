namespace IS_Project
{
    partial class QuizRetake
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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.quizidtb = new System.Windows.Forms.TextBox();
            this.tnametb = new System.Windows.Forms.TextBox();
            this.richTextBox1 = new System.Windows.Forms.RichTextBox();
            this.lblreason = new System.Windows.Forms.Label();
            this.sendrequestb = new System.Windows.Forms.Button();
            this.label5 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Location = new System.Drawing.Point(69, 138);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(45, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Quiz ID:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Location = new System.Drawing.Point(69, 181);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(84, 13);
            this.label2.TabIndex = 1;
            this.label2.Text = "Teacher Name :";
            // 
            // quizidtb
            // 
            this.quizidtb.Location = new System.Drawing.Point(168, 135);
            this.quizidtb.Name = "quizidtb";
            this.quizidtb.Size = new System.Drawing.Size(100, 20);
            this.quizidtb.TabIndex = 3;
            // 
            // tnametb
            // 
            this.tnametb.Location = new System.Drawing.Point(168, 174);
            this.tnametb.Name = "tnametb";
            this.tnametb.Size = new System.Drawing.Size(100, 20);
            this.tnametb.TabIndex = 4;
            // 
            // richTextBox1
            // 
            this.richTextBox1.Location = new System.Drawing.Point(72, 242);
            this.richTextBox1.Name = "richTextBox1";
            this.richTextBox1.Size = new System.Drawing.Size(405, 77);
            this.richTextBox1.TabIndex = 6;
            this.richTextBox1.Text = "";
            // 
            // lblreason
            // 
            this.lblreason.AutoSize = true;
            this.lblreason.BackColor = System.Drawing.Color.Transparent;
            this.lblreason.Location = new System.Drawing.Point(69, 226);
            this.lblreason.Name = "lblreason";
            this.lblreason.Size = new System.Drawing.Size(44, 13);
            this.lblreason.TabIndex = 7;
            this.lblreason.Text = "Reason";
            // 
            // sendrequestb
            // 
            this.sendrequestb.Location = new System.Drawing.Point(376, 325);
            this.sendrequestb.Name = "sendrequestb";
            this.sendrequestb.Size = new System.Drawing.Size(101, 45);
            this.sendrequestb.TabIndex = 8;
            this.sendrequestb.Text = "Send Request";
            this.sendrequestb.UseVisualStyleBackColor = true;
            this.sendrequestb.Click += new System.EventHandler(this.sendrequestb_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.Transparent;
            this.label5.Font = new System.Drawing.Font("Showcard Gothic", 15.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(154, 60);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(260, 27);
            this.label5.TabIndex = 9;
            this.label5.Text = "Quiz Retake Request";
            // 
            // QuizRetake
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::IS_Project.Properties.Resources.pngtree_yellow_geometric_blue_background_picture_image_1279405;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(552, 401);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.sendrequestb);
            this.Controls.Add(this.lblreason);
            this.Controls.Add(this.richTextBox1);
            this.Controls.Add(this.tnametb);
            this.Controls.Add(this.quizidtb);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.DoubleBuffered = true;
            this.Name = "QuizRetake";
            this.Text = "QuizRetake";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox quizidtb;
        private System.Windows.Forms.TextBox tnametb;
        private System.Windows.Forms.RichTextBox richTextBox1;
        private System.Windows.Forms.Label lblreason;
        private System.Windows.Forms.Button sendrequestb;
        private System.Windows.Forms.Label label5;
    }
}