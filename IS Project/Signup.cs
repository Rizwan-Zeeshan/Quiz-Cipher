using System;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace IS_Project
{
    public partial class Signup : Form
    {
        public Signup()
        {
            InitializeComponent();
            passwordtb.PasswordChar = '*';
        }

        private void signupbtn_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(usernametb.Text) ||
                string.IsNullOrWhiteSpace(passwordtb.Text) ||
                (!studentrb.Checked && !adminrb.Checked && !teacherrb.Checked))
            {
                MessageBox.Show("All fields are required, and a role must be selected.");
                return;
            }

            string username = usernametb.Text.Trim();
            string rawPassword = passwordtb.Text.Trim();
            string hashedPassword = ComputeSha256Hash(rawPassword);

            string role = studentrb.Checked ? "Student" :
                          adminrb.Checked ? "Admin" : "Teacher";

            if (role == "Admin")
            {
                string connectionString = "server=localhost;user=root;password=Rizwan123;database=isdb";
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    try
                    {
                        connection.Open();
                        string checkAdminQuery = "SELECT COUNT(*) FROM users WHERE role = 'Admin'";
                        MySqlCommand checkAdminCommand = new MySqlCommand(checkAdminQuery, connection);
                        int adminCount = Convert.ToInt32(checkAdminCommand.ExecuteScalar());

                        if (adminCount > 0)
                        {
                            MessageBox.Show("An admin already exists. Only one admin is allowed.");
                            return;
                        }

                        string query = "INSERT INTO users (username, password, role) VALUES (@username, @password, @role)";
                        MySqlCommand command = new MySqlCommand(query, connection);
                        command.Parameters.AddWithValue("@username", username);
                        command.Parameters.AddWithValue("@password", hashedPassword);
                        command.Parameters.AddWithValue("@role", role);
                        command.ExecuteNonQuery();

                        MessageBox.Show("Admin registered successfully!");

                    }
                    catch (MySqlException ex)
                    {
                        MessageBox.Show("Error: " + ex.Message);
                    }
                }
            }
            else
            {
                string connectionString = "server=localhost;user=root;password=Rizwan123;database=isdb";
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    try
                    {
                        connection.Open();
                        string query = "INSERT INTO users (username, password, role) VALUES (@username, @password, @role)";
                        MySqlCommand command = new MySqlCommand(query, connection);
                        command.Parameters.AddWithValue("@username", username);
                        command.Parameters.AddWithValue("@password", hashedPassword);
                        command.Parameters.AddWithValue("@role", role);
                        command.ExecuteNonQuery();

                        MessageBox.Show("User registered successfully!");
                    }
                    catch (MySqlException ex)
                    {
                        MessageBox.Show("Error: " + ex.Message);
                    }
                }

            }
            Login loginForm = new Login();
            loginForm.Show();
            loginForm.FormClosed += (s, args) => this.Show();
            this.Hide();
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
}
