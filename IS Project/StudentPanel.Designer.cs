namespace IS_Project
{
    partial class StudentPanel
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
            this.viewquizbtn = new System.Windows.Forms.Button();
            this.quizresult = new System.Windows.Forms.Button();
            this.checksolution = new System.Windows.Forms.Button();
            this.displayattemptquizbtn = new System.Windows.Forms.Button();
            this.qrrequesttb = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // viewquizbtn
            // 
            this.viewquizbtn.Location = new System.Drawing.Point(77, 52);
            this.viewquizbtn.Name = "viewquizbtn";
            this.viewquizbtn.Size = new System.Drawing.Size(119, 58);
            this.viewquizbtn.TabIndex = 0;
            this.viewquizbtn.Text = "Attempt Quiz";
            this.viewquizbtn.UseVisualStyleBackColor = true;
            this.viewquizbtn.Click += new System.EventHandler(this.viewquizbtn_Click);
            // 
            // quizresult
            // 
            this.quizresult.Location = new System.Drawing.Point(288, 49);
            this.quizresult.Name = "quizresult";
            this.quizresult.Size = new System.Drawing.Size(119, 61);
            this.quizresult.TabIndex = 2;
            this.quizresult.Text = "Quiz Result";
            this.quizresult.UseVisualStyleBackColor = true;
            this.quizresult.Click += new System.EventHandler(this.quizresult_Click);
            // 
            // checksolution
            // 
            this.checksolution.Location = new System.Drawing.Point(77, 232);
            this.checksolution.Name = "checksolution";
            this.checksolution.Size = new System.Drawing.Size(119, 61);
            this.checksolution.TabIndex = 3;
            this.checksolution.Text = "Check Solution";
            this.checksolution.UseVisualStyleBackColor = true;
            this.checksolution.Click += new System.EventHandler(this.checksolution_Click);
            // 
            // displayattemptquizbtn
            // 
            this.displayattemptquizbtn.Location = new System.Drawing.Point(288, 232);
            this.displayattemptquizbtn.Name = "displayattemptquizbtn";
            this.displayattemptquizbtn.Size = new System.Drawing.Size(128, 61);
            this.displayattemptquizbtn.TabIndex = 4;
            this.displayattemptquizbtn.Text = "Display Attempt Quiz";
            this.displayattemptquizbtn.UseVisualStyleBackColor = true;
            this.displayattemptquizbtn.Click += new System.EventHandler(this.displayattemptquizbtn_Click);
            // 
            // qrrequesttb
            // 
            this.qrrequesttb.Location = new System.Drawing.Point(187, 143);
            this.qrrequesttb.Name = "qrrequesttb";
            this.qrrequesttb.Size = new System.Drawing.Size(119, 64);
            this.qrrequesttb.TabIndex = 5;
            this.qrrequesttb.Text = "Quiz Retake Rquest";
            this.qrrequesttb.UseVisualStyleBackColor = true;
            this.qrrequesttb.Click += new System.EventHandler(this.qrrequesttb_Click);
            // 
            // StudentPanel
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::IS_Project.Properties.Resources.abstract_bokeh_with_soft_light_background_23_2148460294;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(489, 328);
            this.Controls.Add(this.qrrequesttb);
            this.Controls.Add(this.displayattemptquizbtn);
            this.Controls.Add(this.checksolution);
            this.Controls.Add(this.quizresult);
            this.Controls.Add(this.viewquizbtn);
            this.Name = "StudentPanel";
            this.Text = "StudentPanel";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button viewquizbtn;
        private System.Windows.Forms.Button quizresult;
        private System.Windows.Forms.Button checksolution;
        private System.Windows.Forms.Button displayattemptquizbtn;
        private System.Windows.Forms.Button qrrequesttb;
    }
}