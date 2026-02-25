using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace IS_Project
{
    public partial class addTeacher : Form
    {
        public addTeacher()
        {
            InitializeComponent();
        }

        private void addbtn_Click(object sender, EventArgs e)
        {
            if (!teacherrb.Checked)
            {
                MessageBox.Show("Only teacher role can be added here.");
                return;
            }

            if (string.IsNullOrWhiteSpace(usernametb.Text) || string.IsNullOrWhiteSpace(passwordtb.Text))
            {
                MessageBox.Show("Please enter both username and password.");
                return;
            }

            string username = usernametb.Text.Trim();
            string rawPassword = passwordtb.Text.Trim();
            string hashedPassword = ComputeSha256Hash(rawPassword);
            string role = "teacher"; 

            string connectionString = "server=localhost;user=root;password=Rizwan123;database=isdb";

            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                try
                {
                    connection.Open();

                    string checkQuery = "SELECT COUNT(*) FROM users WHERE username = @username";
                    MySqlCommand checkCmd = new MySqlCommand(checkQuery, connection);
                    checkCmd.Parameters.AddWithValue("@username", username);

                    int count = Convert.ToInt32(checkCmd.ExecuteScalar());

                    if (count > 0)
                    {
                        MessageBox.Show("Username already exists. Please choose a different one.");
                        return;
                    }

                    string insertQuery = "INSERT INTO users (username, password, role) VALUES (@username, @password, @role)";
                    MySqlCommand insertCmd = new MySqlCommand(insertQuery, connection);
                    insertCmd.Parameters.AddWithValue("@username", username);
                    insertCmd.Parameters.AddWithValue("@password", hashedPassword);
                    insertCmd.Parameters.AddWithValue("@role", role);

                    insertCmd.ExecuteNonQuery();

                    MessageBox.Show("Teacher added successfully!");

                    usernametb.Clear();
                    passwordtb.Clear();
                    teacherrb.Checked = false;
                }
                catch (MySqlException ex)
                {
                    MessageBox.Show("Database Error: " + ex.Message);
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
}
