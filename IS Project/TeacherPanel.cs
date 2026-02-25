using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace IS_Project
{
    public partial class TeacherPanel : Form
    {
        public TeacherPanel()
        {
            InitializeComponent();
        }

        private void cquizbtn_Click(object sender, EventArgs e)
        {
            lblquestion lblquestion = new lblquestion();
            lblquestion.Show();
            lblquestion.FormClosed += (s, args) => this.Show();
            this.Hide();
        }

        private void cancelquizbtn_Click(object sender, EventArgs e)
        {
            cancelquiz cancelquiz = new cancelquiz();
            cancelquiz.Show();
            cancelquiz.FormClosed += (s, args) => this.Show();
            this.Hide();
        }

        private void encryptbtn_Click(object sender, EventArgs e)
        {
            EncryptQuiz encryptQuiz = new EncryptQuiz();
            encryptQuiz.Show();
            encryptQuiz.FormClosed += (s, args) => this.Show();
            this.Hide();
        }

        private void checkrequesttb_Click(object sender, EventArgs e)
        {
            ApprovedRequest approvedRequest = new ApprovedRequest();
            approvedRequest.Show();
            approvedRequest.FormClosed += (s, args) => this.Show();
            this.Hide();
        }
    }
}
