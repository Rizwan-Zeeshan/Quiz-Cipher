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
    public partial class cancelquiz : Form
    {
        public cancelquiz()
        {
            InitializeComponent();
        }

        private void cancelbtn_Click(object sender, EventArgs e)
        {
            string quizNumberText = quiznotb.Text.Trim();

            if (string.IsNullOrEmpty(quizNumberText))
            {
                MessageBox.Show("Please enter a quiz number.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(quizNumberText, out int quizNumber))
            {
                MessageBox.Show("Please enter a valid numeric quiz number.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            DialogResult confirmResult = MessageBox.Show($"Are you sure you want to PERMANENTLY discard Quiz #{quizNumber}?\n\nThis action cannot be undone!",
                                                      "Confirm Discard",
                                                      MessageBoxButtons.YesNo,
                                                      MessageBoxIcon.Warning,
                                                      MessageBoxDefaultButton.Button2);

            if (confirmResult != DialogResult.Yes)
            {
                return;
            }

            string connectionString = "server=localhost;user=root;password=Rizwan123;database=isdb";

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    connection.Open();

                    using (MySqlTransaction transaction = connection.BeginTransaction())
                    {
                        try
                        {
                            string deleteQuestions = "DELETE FROM questions WHERE quiz_id IN (SELECT quiz_id FROM quizzes WHERE quiz_number = @quizNumber)";
                            MySqlCommand cmdQuestions = new MySqlCommand(deleteQuestions, connection, transaction);
                            cmdQuestions.Parameters.AddWithValue("@quizNumber", quizNumber);
                            int questionsDeleted = cmdQuestions.ExecuteNonQuery();

                            string deleteQuiz = "DELETE FROM quizzes WHERE quiz_number = @quizNumber";
                            MySqlCommand cmdQuiz = new MySqlCommand(deleteQuiz, connection, transaction);
                            cmdQuiz.Parameters.AddWithValue("@quizNumber", quizNumber);
                            int quizzesDeleted = cmdQuiz.ExecuteNonQuery();

                            if (quizzesDeleted == 0)
                            {
                                MessageBox.Show($"Quiz #{quizNumber} not found in the database.", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                transaction.Rollback();
                                return;
                            }

                            transaction.Commit();

                            MessageBox.Show($"Successfully discarded Quiz #{quizNumber} and its {questionsDeleted} related questions.",
                                           "Success",
                                           MessageBoxButtons.OK,
                                           MessageBoxIcon.Information);

                            quiznotb.Text = "";
                        }
                        catch (Exception ex)
                        {
                            transaction.Rollback();
                            MessageBox.Show($"Error discarding quiz: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Connection error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
