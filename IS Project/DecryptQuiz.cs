using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using System.Timers;

namespace IS_Project
{
    public partial class DecryptQuiz : Form
    {
        private int quizId;
        private DateTime quizStartTime;
        private System.Timers.Timer countdownTimer;
        private const int QuizDurationMinutes = 2;
        private TimeSpan timeRemaining;

        public DecryptQuiz(int quizId)
        {
            InitializeComponent();
            this.quizId = quizId;

            if (IsQuizTimeExpired() && !IsWithinQuizWindow())
            {
                MessageBox.Show($"It's not time for the quiz. You must wait for the scheduled or approved retake time.\n" +
                                $"Username: {Session.LoggedInUsername}\nQuiz ID: {quizId}",
                                "Quiz Not Available", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
                return;
            }

            quizStartTime = DateTime.Now;
            timeRemaining = TimeSpan.FromMinutes(QuizDurationMinutes);

            UncheckAllRadioButtons();
            SetupRadioButtonGroups();
            InitializeCountdownTimer();
            LoadQuiz();
        }

        private void UncheckAllRadioButtons()
        {
            arb.Checked = false;
            brb.Checked = false;
            crb.Checked = false;
            drb.Checked = false;
            radioButton1.Checked = false;
            radioButton2.Checked = false;
            radioButton3.Checked = false;
            radioButton4.Checked = false;
        }

        private bool IsQuizTimeExpired()
        {
            string connectionString = "server=localhost;user=root;password=Rizwan123;database=isdb";
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                connection.Open();

                string quizTimeQuery = "SELECT quiz_date, quiz_time FROM quizzes WHERE quiz_id = @quizId";
                using (MySqlCommand cmd = new MySqlCommand(quizTimeQuery, connection))
                {
                    cmd.Parameters.AddWithValue("@quizId", quizId);
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            DateTime quizDate = Convert.ToDateTime(reader["quiz_date"]);
                            TimeSpan quizTime = TimeSpan.Parse(reader["quiz_time"].ToString());
                            DateTime quizStartDateTime = quizDate.Add(quizTime);
                            DateTime quizEndDateTime = quizStartDateTime.AddMinutes(QuizDurationMinutes);

                            return DateTime.Now > quizEndDateTime;
                        }
                    }
                }
            }
            return false;
        }

        private void InitializeCountdownTimer()
        {
            countdownTimer = new System.Timers.Timer(1000);
            countdownTimer.Elapsed += UpdateCountdown;
            countdownTimer.AutoReset = true;
            countdownTimer.Enabled = true;
        }

        private void UpdateCountdown(object sender, ElapsedEventArgs e)
        {
            timeRemaining = TimeSpan.FromMinutes(QuizDurationMinutes) - (DateTime.Now - quizStartTime);

            if (timeRemaining.TotalSeconds <= 0)
            {
                timeRemaining = TimeSpan.Zero;
                countdownTimer.Stop();

                this.Invoke((MethodInvoker)delegate
                {
                    label24.Text = "00:00";
                    MessageBox.Show($"Time's up! The {QuizDurationMinutes}-minute quiz will be automatically submitted.",
                                  "Time Expired", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    SubmitQuiz();
                    this.Close();
                });
                return;
            }

            this.Invoke((MethodInvoker)delegate
            {
                label24.Text = $"{timeRemaining.Minutes:D2}:{timeRemaining.Seconds:D2}";
            });
        }

        private void SetupRadioButtonGroups()
        {
            var group1 = new List<RadioButton> { arb, brb, crb, drb };
            var group2 = new List<RadioButton> { radioButton4, radioButton3, radioButton2, radioButton1 };

            SetupRadioButtonGroup(group1);
            SetupRadioButtonGroup(group2);
        }

        private bool HasApprovedRetakeRequest()
        {
            string connectionString = "server=localhost;user=root;password=Rizwan123;database=isdb";
            string studentUsername = Session.LoggedInUsername;

            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                try
                {
                    connection.Open();

                    DateTime currentDateTime = DateTime.Now;

                    string query = @"SELECT retake_date, retake_time FROM quiz_retake_requests 
                                     WHERE student_username = @student 
                                     AND quiz_id = @quizId 
                                     AND status = 'Approved'";

                    using (MySqlCommand cmd = new MySqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@student", studentUsername);
                        cmd.Parameters.AddWithValue("@quizId", quizId);

                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                DateTime retakeDate = Convert.ToDateTime(reader["retake_date"]);
                                TimeSpan retakeTime = TimeSpan.Parse(reader["retake_time"].ToString());

                                DateTime retakeStartDateTime = retakeDate.Add(retakeTime);
                                DateTime retakeEndDateTime = retakeStartDateTime.AddMinutes(QuizDurationMinutes);

                                return currentDateTime >= retakeStartDateTime && currentDateTime <= retakeEndDateTime;
                            }
                        }
                    }
                }
                catch (MySqlException ex)
                {
                    MessageBox.Show("Error checking retake requests: " + ex.Message);
                    return false;
                }
            }

            return false;
        }

        private void SetupRadioButtonGroup(List<RadioButton> radioButtons)
        {
            foreach (var radio in radioButtons)
            {
                radio.AutoCheck = false;
                radio.Click += (sender, e) =>
                {
                    var clickedRadio = (RadioButton)sender;
                    if (!clickedRadio.Checked)
                    {
                        clickedRadio.Checked = true;
                        foreach (var otherRadio in radioButtons)
                        {
                            if (otherRadio != clickedRadio) otherRadio.Checked = false;
                        }
                    }
                };
            }
        }

        private void LoadQuiz()
        {
            string connectionString = "server=localhost;user=root;password=Rizwan123;database=isdb";

            Label[] questionLabels = { label11, label16 };
            Label[] optionALabels = { label12, label17 };
            Label[] optionBLabels = { label13, label18 };
            Label[] optionCLabels = { label14, label19 };
            Label[] optionDLabels = { label15, label20 };

            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                connection.Open();

                string quizInfoQuery = "SELECT quiz_number, total_marks, quiz_date, quiz_time FROM quizzes WHERE quiz_id = @quizId";
                using (MySqlCommand quizInfoCmd = new MySqlCommand(quizInfoQuery, connection))
                {
                    quizInfoCmd.Parameters.AddWithValue("@quizId", quizId);
                    using (MySqlDataReader quizReader = quizInfoCmd.ExecuteReader())
                    {
                        if (quizReader.Read())
                        {
                            label9.Text = quizReader["quiz_number"].ToString();
                            label10.Text = quizReader["total_marks"].ToString();
                            label21.Text = Convert.ToDateTime(quizReader["quiz_date"]).ToString("yyyy-MM-dd");
                            label22.Text = TimeSpan.Parse(quizReader["quiz_time"].ToString()).ToString(@"hh\:mm");
                        }
                    }
                }

                string questionQuery = "SELECT question_text, option_a, option_b, option_c, option_d, encryption_key, iv " +
                                     "FROM questions WHERE quiz_id = @quizId AND is_encrypted = 1";
                using (MySqlCommand cmd = new MySqlCommand(questionQuery, connection))
                {
                    cmd.Parameters.AddWithValue("@quizId", quizId);
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        int index = 0;
                        while (reader.Read() && index < 2)
                        {
                            string encryptedQuestion = reader.GetString("question_text");
                            string encryptedA = reader.GetString("option_a");
                            string encryptedB = reader.GetString("option_b");
                            string encryptedC = reader.GetString("option_c");
                            string encryptedD = reader.GetString("option_d");
                            string base64Key = reader.GetString("encryption_key");
                            string base64IV = reader.GetString("iv");

                            byte[] key = Convert.FromBase64String(base64Key);
                            byte[] iv = Convert.FromBase64String(base64IV);

                            questionLabels[index].Text = Decrypt(encryptedQuestion, key, iv);
                            optionALabels[index].Text = Decrypt(encryptedA, key, iv);
                            optionBLabels[index].Text = Decrypt(encryptedB, key, iv);
                            optionCLabels[index].Text = Decrypt(encryptedC, key, iv);
                            optionDLabels[index].Text = Decrypt(encryptedD, key, iv);

                            index++;
                        }
                    }
                }
            }

            label24.Text = "05:00";
        }

        private string Decrypt(string encryptedText, byte[] key, byte[] iv)
        {
            if (string.IsNullOrEmpty(encryptedText)) return string.Empty;

            byte[] buffer = Convert.FromBase64String(encryptedText);

            using (Aes aes = Aes.Create())
            {
                aes.Key = key;
                aes.IV = iv;

                ICryptoTransform decryptor = aes.CreateDecryptor(aes.Key, aes.IV);
                using (MemoryStream ms = new MemoryStream(buffer))
                using (CryptoStream cs = new CryptoStream(ms, decryptor, CryptoStreamMode.Read))
                using (StreamReader sr = new StreamReader(cs))
                {
                    return sr.ReadToEnd();
                }
            }
        }

        private void createquizbtn_Click(object sender, EventArgs e)
        {
            SubmitQuiz();
        }

        private void SubmitQuiz()
        {
            string studentUsername = Session.LoggedInUsername;
            int quizId = int.Parse(label9.Text);
            string connectionString = "server=localhost;user=root;password=Rizwan123;database=isdb";

            Dictionary<int, char> answers = new Dictionary<int, char>();

            if (arb.Checked) answers[1] = 'A';
            else if (brb.Checked) answers[1] = 'B';
            else if (crb.Checked) answers[1] = 'C';
            else if (drb.Checked) answers[1] = 'D';

            if (radioButton4.Checked) answers[2] = 'A';
            else if (radioButton3.Checked) answers[2] = 'B';
            else if (radioButton2.Checked) answers[2] = 'C';
            else if (radioButton1.Checked) answers[2] = 'D';

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();

                    foreach (var entry in answers)
                    {
                        int questionNum = entry.Key;
                        char selectedOption = entry.Value;

                        string insertQuery = @"INSERT INTO quiz_submissions   
                                          (quiz_id, student_username, question_number, selected_option, submission_time)  
                                          VALUES (@quizId, @username, @questionNum, @selectedOption, NOW())";

                        using (MySqlCommand cmd = new MySqlCommand(insertQuery, conn))
                        {
                            cmd.Parameters.AddWithValue("@quizId", quizId);
                            cmd.Parameters.AddWithValue("@username", studentUsername);
                            cmd.Parameters.AddWithValue("@questionNum", questionNum);
                            cmd.Parameters.AddWithValue("@selectedOption", selectedOption);

                            cmd.ExecuteNonQuery();
                        }
                    }

                    MessageBox.Show("Quiz submitted successfully!", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error submitting quiz: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool IsWithinQuizWindow()
        {
            DateTime currentDateTime = DateTime.Now;
            string connectionString = "server=localhost;user=root;password=Rizwan123;database=isdb";
            string studentUsername = Session.LoggedInUsername;

            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                connection.Open();

                string query = "SELECT quiz_date, quiz_time FROM quizzes WHERE quiz_id = @quizId";
                using (MySqlCommand cmd = new MySqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@quizId", quizId);
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            DateTime quizDate = Convert.ToDateTime(reader["quiz_date"]);
                            TimeSpan quizTime = TimeSpan.Parse(reader["quiz_time"].ToString());

                            DateTime quizStartDateTime = quizDate.Add(quizTime);
                            DateTime quizEndDateTime = quizStartDateTime.AddMinutes(QuizDurationMinutes);

                            return currentDateTime >= quizStartDateTime && currentDateTime <= quizEndDateTime;
                        }
                    }
                }
            }

            return HasApprovedRetakeRequest();
        }

    }
}

