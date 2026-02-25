using System;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace IS_Project
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
            passwordtb.PasswordChar = '*';
        }

        private void loginbtn_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(usernametb.Text) || string.IsNullOrWhiteSpace(passwordtb.Text))
            {
                MessageBox.Show("Username and password are required.");
                return;
            }

            string username = usernametb.Text.Trim();
            string rawPassword = passwordtb.Text.Trim();
            string hashedPassword = ComputeSha256Hash(rawPassword);

            string connectionString = "server=localhost;user=root;password=Rizwan123;database=isdb";

            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                try
                {
                    connection.Open();

                    string query = "SELECT * FROM users WHERE username = @username AND password = @password";
                    MySqlCommand command = new MySqlCommand(query, connection);
                    command.Parameters.AddWithValue("@username", username);
                    command.Parameters.AddWithValue("@password", hashedPassword);

                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            string role = reader["role"].ToString();
                            Session.LoggedInUsername = reader["username"].ToString();
                            Session.LoggedInRole = role;

                            MessageBox.Show($"Account verification is completed.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            this.Hide();
                            GmailForm gf = new GmailForm();
                            gf.Show();
                            gf.FormClosed += (s, args) => this.Close();
                        }
                        else
                        {
                            MessageBox.Show("Invalid username or password.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
                catch (MySqlException ex)
                {
                    MessageBox.Show("Error: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private string ComputeSha256Hash(string rawData)
        {
            using (SHA256 sha256Hash = SHA256.Create())
            {
                byte[] bytes = sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(rawData));
                StringBuilder builder = new StringBuilder();
                foreach (byte b in bytes)
                {
                    builder.Append(b.ToString("x2"));
                }
                return builder.ToString();
            }
        }
    }

    public static class Session
    {
        public static string LoggedInUsername { get; set; }
        public static string LoggedInRole { get; set; }
        public static string GeneratedOTP { get; set; }
    }
}
