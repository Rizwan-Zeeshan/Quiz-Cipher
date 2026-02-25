using MySql.Data.MySqlClient;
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
    public partial class QuizRetake : Form
    {
        public QuizRetake()
        {
            InitializeComponent();
        }

        private void sendrequestb_Click(object sender, EventArgs e)
        {
            string connectionString = "server=localhost;user=root;password=Rizwan123;database=isdb";
            string username = Session.LoggedInUsername;
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    string insertQuery = "INSERT INTO quiz_retake_requests (student_username, teacher_username, quiz_id, comment) " +
                                         "VALUES (@student, @teacher, @quizId, @comment)";

                    MySqlCommand cmd = new MySqlCommand(insertQuery, connection);
                    cmd.Parameters.AddWithValue("@student", username);
                    cmd.Parameters.AddWithValue("@teacher", tnametb.Text.Trim());
                    cmd.Parameters.AddWithValue("@quizId", Convert.ToInt32(quizidtb.Text.Trim()));
                    cmd.Parameters.AddWithValue("@comment", richTextBox1.Text.Trim());

                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Request sent to teacher.");
                }
                catch (MySqlException ex)
                {
                    MessageBox.Show("Error sending request: " + ex.Message);
                }
            }
        }
    }
}
