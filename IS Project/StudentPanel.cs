using System;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace IS_Project
{
    public partial class StudentPanel : Form
    {
        public StudentPanel()
        {
            InitializeComponent();
        }

        private void viewquizbtn_Click(object sender, EventArgs e)
        {
            string input = PromptForInput("Enter Quiz Number:", "View Quiz");

            if (!int.TryParse(input, out int quizNumber))
            {
                MessageBox.Show("Invalid quiz number.");
                return;
            }

            string connectionString = "server=localhost;user=root;password=Rizwan123;database=isdb";

            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                try
                {
                    connection.Open();

                    string quizQuery = @"SELECT quiz_id 
                                         FROM quizzes 
                                         WHERE quiz_number = @quizNumber 
                                           AND quiz_date = CURDATE() 
                                           AND quiz_time <= CURTIME()";

                    MySqlCommand quizCmd = new MySqlCommand(quizQuery, connection);
                    quizCmd.Parameters.AddWithValue("@quizNumber", quizNumber);

                    object result = quizCmd.ExecuteScalar();
                    if (result == null)
                    {
                        MessageBox.Show("No quiz available now with this number, or it's not the right time/date.");
                        return;
                    }

                    int quizId = Convert.ToInt32(result);

                    // Open the quiz decryption form and pass the quiz ID
                    DecryptQuiz decryptQuiz = new DecryptQuiz(quizId);
                    decryptQuiz.Show();
                    this.Hide();

                    decryptQuiz.FormClosed += (s, args) => this.Show();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }

        private string PromptForInput(string prompt, string title)
        {
            using (Form promptForm = new Form())
            {
                promptForm.Width = 400;
                promptForm.Height = 150;
                promptForm.Text = title;

                Label textLabel = new Label() { Left = 20, Top = 20, Text = prompt, Width = 350 };
                TextBox inputBox = new TextBox() { Left = 20, Top = 50, Width = 350 };
                Button confirmation = new Button() { Text = "OK", Left = 150, Width = 100, Top = 80, DialogResult = DialogResult.OK };

                promptForm.Controls.Add(textLabel);
                promptForm.Controls.Add(inputBox);
                promptForm.Controls.Add(confirmation);
                promptForm.AcceptButton = confirmation;

                return promptForm.ShowDialog() == DialogResult.OK ? inputBox.Text : string.Empty;
            }
        }

        private void displayattemptquiz_Click(object sender, EventArgs e)
        {
            DisplayAttemptQuiz displayAttemptQuiz = new DisplayAttemptQuiz();
            displayAttemptQuiz.Show();
            displayAttemptQuiz.FormClosed += (s, args) => this.Show();
            this.Hide();
        }

        private void quizresult_Click(object sender, EventArgs e)
        {
            QuizResult quizResult = new QuizResult();
            quizResult.Show();
            quizResult.FormClosed += (s, args) => this.Show();
            this.Hide();
        }

        private void displayquizbtn_Click(object sender, EventArgs e)
        {
            DisplayAttemptQuiz displayAttemptQuiz = new DisplayAttemptQuiz();
            displayAttemptQuiz.Show();
            displayAttemptQuiz.FormClosed += (s, args) => this.Show();
            this.Hide();
        }

        private void checksolution_Click(object sender, EventArgs e)
        {
            Solution solution = new Solution();
            solution.Show();
            solution.FormClosed += (s, args) => this.Show();
            this.Hide();
        }

        private void displaybtn_Click(object sender, EventArgs e)
        {
            DisplayAttemptQuiz displayAttemptQuiz = new DisplayAttemptQuiz();
            displayAttemptQuiz.Show();
            displayAttemptQuiz.FormClosed += (s, args) => this.Show();
            this.Hide();
        }

        private void displayattemptquizbtn_Click(object sender, EventArgs e)
        {
            DisplayAttemptQuiz displayAttemptQuiz = new DisplayAttemptQuiz();
            displayAttemptQuiz.Show();
            displayAttemptQuiz.FormClosed += (s, args) => this.Show();
            this.Hide();
        }

        private void qrrequesttb_Click(object sender, EventArgs e)
        {
            QuizRetake quizRetake = new QuizRetake();
            quizRetake.Show();
            quizRetake.FormClosed += (s, args) => this.Show();
            this.Hide();
        }
    }
}
