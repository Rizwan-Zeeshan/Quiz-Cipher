using System;
using System.IO;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using System.Security.Cryptography;
using System.Text;

namespace IS_Project
{
    public partial class DisplayAttemptQuiz : Form
    {
        private string connectionString = "server=localhost;user=root;password=Rizwan123;database=isdb";
        private int currentQuestion = 1;

        public DisplayAttemptQuiz()
        {
            InitializeComponent();
        }

        private void displayattemptquizbtn_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(quizidtb.Text.Trim(), out int quizId))
            {
                MessageBox.Show("Please enter a valid Quiz ID.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            DisplayQuizAttempt(quizId);
        }

        private void DisplayQuizAttempt(int quizId)
        {
            string studentUsername = Session.LoggedInUsername;

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    connection.Open();

                    string checkSubmissionQuery = @"SELECT COUNT(*) 
                                                 FROM quiz_submissions 
                                                 WHERE quiz_id = @quizId 
                                                 AND student_username = @username";
                    using (MySqlCommand checkCmd = new MySqlCommand(checkSubmissionQuery, connection))
                    {
                        checkCmd.Parameters.AddWithValue("@quizId", quizId);
                        checkCmd.Parameters.AddWithValue("@username", studentUsername);

                        int submissionCount = Convert.ToInt32(checkCmd.ExecuteScalar());

                        if (submissionCount == 0)
                        {
                            MessageBox.Show("You have not attempted this quiz.", "Information",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                            return;
                        }
                    }

                    // Fetch and decrypt questions and options
                    string fetchQuestionsQuery = @"
                        WITH OrderedQuestions AS (
                            SELECT 
                                question_id,
                                quiz_id,
                                question_text,
                                option_a,
                                option_b,
                                option_c,
                                option_d,
                                encryption_key,
                                iv,
                                ROW_NUMBER() OVER (PARTITION BY quiz_id ORDER BY question_id) AS question_number
                            FROM questions
                            WHERE quiz_id = @quizId
                        )
                        SELECT question_number, question_text, option_a, option_b, option_c, option_d, encryption_key, iv
                        FROM OrderedQuestions
                        ORDER BY question_number;";

                    using (MySqlCommand qcmd = new MySqlCommand(fetchQuestionsQuery, connection))
                    {
                        qcmd.Parameters.AddWithValue("@quizId", quizId);
                        using (MySqlDataReader qReader = qcmd.ExecuteReader())
                        {
                            while (qReader.Read())
                            {
                                int qnum = Convert.ToInt32(qReader["question_number"]);
                                string encryptedQuestion = qReader["question_text"].ToString();
                                string encryptedOptionA = qReader["option_a"].ToString();
                                string encryptedOptionB = qReader["option_b"].ToString();
                                string encryptedOptionC = qReader["option_c"].ToString();
                                string encryptedOptionD = qReader["option_d"].ToString();
                                string keyBase64 = qReader["encryption_key"].ToString();
                                string ivBase64 = qReader["iv"].ToString();

                                // Decrypt all components
                                string decryptedQuestion = AESDecrypt(encryptedQuestion, keyBase64, ivBase64);
                                string decryptedOptionA = AESDecrypt(encryptedOptionA, keyBase64, ivBase64);
                                string decryptedOptionB = AESDecrypt(encryptedOptionB, keyBase64, ivBase64);
                                string decryptedOptionC = AESDecrypt(encryptedOptionC, keyBase64, ivBase64);
                                string decryptedOptionD = AESDecrypt(encryptedOptionD, keyBase64, ivBase64);

                                if (qnum == 1)
                                {
                                    label11.Text = decryptedQuestion;
                                    label12.Text = decryptedOptionA;
                                    label13.Text = decryptedOptionB;
                                    label14.Text = decryptedOptionC;
                                    label15.Text = decryptedOptionD;
                                }
                                else if (qnum == 2)
                                {
                                    label16.Text = decryptedQuestion;
                                    label17.Text = decryptedOptionA;
                                    label18.Text = decryptedOptionB;
                                    label19.Text = decryptedOptionC;
                                    label20.Text = decryptedOptionD;
                                }
                            }
                        }
                    }

                    string fetchAnswersQuery = @"SELECT question_number, selected_option
                                             FROM quiz_submissions
                                             WHERE quiz_id = @quizId
                                             AND student_username = @username
                                             ORDER BY question_number";

                    using (MySqlCommand cmd = new MySqlCommand(fetchAnswersQuery, connection))
                    {
                        cmd.Parameters.AddWithValue("@quizId", quizId);
                        cmd.Parameters.AddWithValue("@username", studentUsername);

                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                int questionNumber = Convert.ToInt32(reader["question_number"]);
                                string selectedOption = reader["selected_option"].ToString();

                                if (questionNumber == 1)
                                {
                                    SetSelectedRadioForQuestion1(selectedOption);
                                }
                                else if (questionNumber == 2)
                                {
                                    SetSelectedRadioForQuestion2(selectedOption);
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading quiz attempt: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string AESDecrypt(string encryptedText, string keyBase64, string ivBase64)
        {
            byte[] cipherBytes = Convert.FromBase64String(encryptedText);
            byte[] keyBytes = Convert.FromBase64String(keyBase64);
            byte[] ivBytes = Convert.FromBase64String(ivBase64);

            using (var aes = Aes.Create())
            {
                aes.Key = keyBytes;
                aes.IV = ivBytes;

                using (var decryptor = aes.CreateDecryptor())
                using (var ms = new MemoryStream(cipherBytes))
                using (var cs = new CryptoStream(ms, decryptor, CryptoStreamMode.Read))
                using (var sr = new StreamReader(cs))
                {
                    return sr.ReadToEnd();
                }
            }
        }

        private void SetSelectedRadioForQuestion1(string selectedOption)
        {
            if (selectedOption == "A") arb.Checked = true;
            if (selectedOption == "B") brb.Checked = true;
            if (selectedOption == "C") crb.Checked = true;
            if (selectedOption == "D") drb.Checked = true;
        }

        private void SetSelectedRadioForQuestion2(string selectedOption)
        {
            if (selectedOption == "A") radioButton4.Checked = true;
            if (selectedOption == "B") radioButton3.Checked = true;
            if (selectedOption == "C") radioButton2.Checked = true;
            if (selectedOption == "D") radioButton1.Checked = true;
        }

        private void showAnswerButton_Click(object sender, EventArgs e)
        {
            if (currentQuestion == 1)
            {
                DisplayAnswerForQuestion(1);
                currentQuestion = 2;
                displayattemptquizbtn.Text = "Show Answer for Question 2";
            }
            else if (currentQuestion == 2)
            {
                DisplayAnswerForQuestion(2);
                displayattemptquizbtn.Enabled = false;

                DisableRadioButtons(panel1);
                DisableRadioButtons(panel2);
            }
        }

        private void DisplayAnswerForQuestion(int questionNumber)
        {
            if (questionNumber == 1)
            {
                MessageBox.Show($"Answer for Question 1: {GetSelectedAnswerForQuestion1()}");
            }
            else if (questionNumber == 2)
            {
                MessageBox.Show($"Answer for Question 2: {GetSelectedAnswerForQuestion2()}");
            }
        }

        private string GetSelectedAnswerForQuestion1()
        {
            if (arb.Checked) return "A";
            if (brb.Checked) return "B";
            if (crb.Checked) return "C";
            if (drb.Checked) return "D";
            return "No answer selected";
        }

        private string GetSelectedAnswerForQuestion2()
        {
            if (radioButton1.Checked) return "D";
            if (radioButton2.Checked) return "C";
            if (radioButton3.Checked) return "B";
            if (radioButton4.Checked) return "A";
            return "No answer selected";
        }

        private void DisableRadioButtons(Panel panel)
        {
            foreach (Control control in panel.Controls)
            {
                if (control is RadioButton rb)
                {
                    rb.Enabled = false;
                }
            }
        }

        private void arb_CheckedChanged(object sender, EventArgs e)
        {
        }

        private void DisplayAttemptQuiz_Load(object sender, EventArgs e)
        {

        }
    }
}