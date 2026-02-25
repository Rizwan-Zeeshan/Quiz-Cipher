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
    public partial class UserData : Form
    {
        public UserData()
        {
            InitializeComponent();
        }

        private void addstudentbtn_Click(object sender, EventArgs e)
        {
            AddStudent addStudent = new AddStudent();
            addStudent.Show();
            addStudent.FormClosed += (s, args) => this.Show();
            this.Hide();
        }

        private void removestudentbtn_Click(object sender, EventArgs e)
        {
            Remove remove = new Remove();
            remove.Show();
            remove.FormClosed += (s, args) => this.Show();
            this.Hide();
        }

        private void displaystudentbtn_Click(object sender, EventArgs e)
        {
            displayUsers displayUsers = new displayUsers();
            displayUsers.Show();
            displayUsers.FormClosed += (s, args) => this.Show();
            this.Hide();
        }
    }
}
