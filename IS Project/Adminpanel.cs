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
    public partial class Adminpanel : Form
    {
        public Adminpanel()
        {
            InitializeComponent();
        }

        private void usersbtn_Click(object sender, EventArgs e)
        {
            UserData userData = new UserData();
            userData.Show();
            userData.FormClosed += (s, args) => this.Show();
            this.Hide();
        }

        private void securitybtn_Click(object sender, EventArgs e)
        {
            addTeacher addTeacher = new addTeacher();
            addTeacher.Show();
            addTeacher.FormClosed += (s, args) => this.Show();
            this.Hide();
        }

        private void quizbtn_Click(object sender, EventArgs e)
        {
            Performance performance = new Performance();
            performance.Show();
            performance.FormClosed += (s, args) => this.Show();
            this.Hide();
        }
    }
}
