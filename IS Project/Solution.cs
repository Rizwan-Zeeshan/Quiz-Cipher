using System;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using System.Security.Cryptography;
using System.Text;
using System.IO;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;

namespace IS_Project
{
    public partial class Solution : Form
    {
        private string connectionString = "server=localhost;user=root;password=Rizwan123;database=isdb";

        public Solution()
        {
            InitializeComponent();
            panel1.Visible = false;
            panel2.Visible = false;
        }

       

        private void DisplayQuizSolution(int quizId)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    connection.Open();

                    string fetchQuestionsQuery = @"
                        SELECT 
                            question_text,
                            option_a,
                            option_b,
                            option_c,
                            option_d,
                            correct_option,
                            encryption_key,
                            iv
                        FROM questions
                        WHERE quiz_id = @quizId
                        ORDER BY question_id;";

                    using (MySqlCommand qcmd = new MySqlCommand(fetchQuestionsQuery, connection))
                    {
                        qcmd.Parameters.AddWithValue("@quizId", quizId);
                        using (MySqlDataReader qReader = qcmd.ExecuteReader())
                        {
                            int questionNumber = 1;

                            while (qReader.Read() && questionNumber <= 2)
                            {
                                string encryptedQuestion = qReader["question_text"].ToString();
                                string encryptedOptionA = qReader["option_a"].ToString();
                                string encryptedOptionB = qReader["option_b"].ToString();
                                string encryptedOptionC = qReader["option_c"].ToString();
                                string encryptedOptionD = qReader["option_d"].ToString();
                                string correctOption = qReader["correct_option"].ToString();
                                string keyBase64 = qReader["encryption_key"].ToString();
                                string ivBase64 = qReader["iv"].ToString();

                                string decryptedQuestion = AESDecrypt(encryptedQuestion, keyBase64, ivBase64);
                                string decryptedOptionA = AESDecrypt(encryptedOptionA, keyBase64, ivBase64);
                                string decryptedOptionB = AESDecrypt(encryptedOptionB, keyBase64, ivBase64);
                                string decryptedOptionC = AESDecrypt(encryptedOptionC, keyBase64, ivBase64);
                                string decryptedOptionD = AESDecrypt(encryptedOptionD, keyBase64, ivBase64);

                                if (questionNumber == 1)
                                {
                                    panel1.Visible = true;
                                    label11.Text = decryptedQuestion;
                                    label12.Text = decryptedOptionA;
                                    label13.Text = decryptedOptionB;
                                    label14.Text = decryptedOptionC;
                                    label15.Text = decryptedOptionD;
                                    SetCorrectAnswer(panel1, correctOption);
                                }
                                else if (questionNumber == 2)
                                {
                                    panel2.Visible = true;
                                    label16.Text = decryptedQuestion;
                                    label17.Text = decryptedOptionA;
                                    label18.Text = decryptedOptionB;
                                    label19.Text = decryptedOptionC;
                                    label20.Text = decryptedOptionD;
                                    SetCorrectAnswer(panel2, correctOption);
                                }

                                questionNumber++;
                            }

                            if (questionNumber == 1)
                            {
                                MessageBox.Show("No questions found for this Quiz ID.", "Information",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading quiz solution: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void displaysolutinbtn_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(quizidtb.Text.Trim(), out int quizId))
            {
                MessageBox.Show("Please enter a valid Quiz ID.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            DisplayQuizSolution(quizId);
        }


        private void SetCorrectAnswer(Panel panel, string correctOption)
        {
            foreach (Control control in panel.Controls)
            {
                if (control is System.Windows.Forms.RadioButton rb)
                {
                    rb.Checked = false;
                    rb.ForeColor = SystemColors.ControlText;
                }
            }

            // Now set the correct radio button
            switch (correctOption)
            {
                case "A":
                    if (panel == panel1) arb.Checked = true;
                    else if (panel == panel2) radioButton4.Checked = true;
                    break;
                case "B":
                    if (panel == panel1) brb.Checked = true;
                    else if (panel == panel2) radioButton3.Checked = true;
                    break;
                case "C":
                    if (panel == panel1) crb.Checked = true;
                    else if (panel == panel2) radioButton2.Checked = true;
                    break;
                case "D":
                    if (panel == panel1) drb.Checked = true;
                    else if (panel == panel2) radioButton1.Checked = true;
                    break;
            }

            // Highlight the correct radio button
            foreach (Control control in panel.Controls)
            {
                if (control is System.Windows.Forms.RadioButton rb && rb.Checked)
                {
                    rb.ForeColor = Color.Green;
                }
            }
        }

        private string AESDecrypt(string encryptedText, string keyBase64, string ivBase64)
        {
            try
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
            catch
            {
                return "[Decryption Error] " + encryptedText;
            }
        }

        private void Solution_Load(object sender, EventArgs e)
        {
            // Initialization code if needed
        }
    }
}