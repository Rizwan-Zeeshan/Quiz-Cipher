using System;
using System.Windows.Forms;

namespace IS_Project
{
    public partial class GmailForm : Form
    {
        private string generatedOtp;

        public GmailForm()
        {
            InitializeComponent();

            otptb.MaxLength = 6;
            otptb.KeyPress += otptb_KeyPress;
        }

        private void loginbtn_Click(object sender, EventArgs e)
        {
            string email = gmailtb.Text.Trim();
            string enteredOtp = otptb.Text.Trim();

            if (string.IsNullOrWhiteSpace(email) || !email.EndsWith("@gmail.com"))
            {
                MessageBox.Show("Please enter a valid Gmail address ending with @gmail.com.");
                return;
            }

            if (enteredOtp.Length != 0 && enteredOtp.Length != 6)
            {
                MessageBox.Show("OTP must be exactly 6 digits.");
                return;
            }

            if (string.IsNullOrWhiteSpace(Session.GeneratedOTP) || enteredOtp.Length == 0)
            {
                generatedOtp = GenerateRandomOTP();
                Session.GeneratedOTP = generatedOtp;
                MessageBox.Show($"Your OTP is: {generatedOtp}", "OTP Generated", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (enteredOtp == Session.GeneratedOTP)
            {
                MessageBox.Show("Two Step authentication is completed successfuly.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.Hide();
                string role = Session.LoggedInRole;

                if (role == "student")
                {
                    StudentPanel sf = new StudentPanel();
                    sf.Show();
                    sf.FormClosed += (s, args) => this.Close();
                }
                else if (role == "teacher")
                {
                    TeacherPanel tf = new TeacherPanel();
                    tf.Show();
                    tf.FormClosed += (s, args) => this.Close();
                }
                else if (role == "admin")
                {
                    Adminpanel af = new Adminpanel();
                    af.Show();
                    af.FormClosed += (s, args) => this.Close();
                }
            }
            else
            {
                generatedOtp = GenerateRandomOTP();
                Session.GeneratedOTP = generatedOtp;
                MessageBox.Show($"Invalid OTP. New OTP is: {generatedOtp}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string GenerateRandomOTP()
        {
            Random rand = new Random();
            return rand.Next(100000, 999999).ToString();
        }

        private void otptb_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void gmailtb_TextChanged(object sender, EventArgs e)
        {
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
        }
    }
}
