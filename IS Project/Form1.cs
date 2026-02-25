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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void signupbtn_Click(object sender, EventArgs e)
        {
            Signup signup = new Signup();
            signup.Show();
            signup.FormClosed += (s, args) => this.Close();
            this.Hide();
        }

        private void loginbtn_Click(object sender, EventArgs e)
        {
            Login login = new Login();
            login.Show();
            login.FormClosed += (s, args) => this.Close();
            this.Hide();
        }
    }
}
