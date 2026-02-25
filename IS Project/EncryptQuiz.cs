using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;

namespace IS_Project
{
    public partial class EncryptQuiz : Form
    {
        public EncryptQuiz()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(quiznotb.Text, out int quizNumber))
            {
                MessageBox.Show("Please enter a valid quiz number");
                return;
            }

            try
            {
                string connectionString = "server=localhost;user=root;password=Rizwan123;database=isdb";

                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    connection.Open();

                    using (Aes aesAlg = Aes.Create())
                    {
                        aesAlg.KeySize = 256;
                        aesAlg.GenerateKey();
                        aesAlg.GenerateIV();

                        string keyBase64 = Convert.ToBase64String(aesAlg.Key);
                        string ivBase64 = Convert.ToBase64String(aesAlg.IV);

                        int quizId = GetQuizId(connection, quizNumber);
                        if (quizId == -1)
                        {
                            MessageBox.Show("Quiz not found");
                            return;
                        }

                        DataTable questions = GetQuestions(connection, quizId);

                        foreach (DataRow row in questions.Rows)
                        {
                            int questionId = Convert.ToInt32(row["question_id"]);
                            EncryptQuestion(connection, questionId, row, aesAlg.Key, aesAlg.IV);
                        }

                        MessageBox.Show($"Successfully encrypted {questions.Rows.Count} questions for Quiz #{quizNumber}");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Encryption failed: {ex.Message}");
            }
        }

        private int GetQuizId(MySqlConnection connection, int quizNumber)
        {
            string query = "SELECT quiz_id FROM quizzes WHERE quiz_number = @quizNumber";
            MySqlCommand cmd = new MySqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@quizNumber", quizNumber);

            object result = cmd.ExecuteScalar();
            return result != null ? Convert.ToInt32(result) : -1;
        }

        private DataTable GetQuestions(MySqlConnection connection, int quizId)
        {
            string query = "SELECT question_id, question_text, option_a, option_b, option_c, option_d FROM questions WHERE quiz_id = @quizId AND is_encrypted = 0";
            MySqlCommand cmd = new MySqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@quizId", quizId);

            DataTable dt = new DataTable();
            dt.Load(cmd.ExecuteReader());
            return dt;
        }

        private void EncryptQuestion(MySqlConnection connection, int questionId, DataRow row, byte[] key, byte[] iv)
        {
            string query = @"UPDATE questions 
                            SET question_text = @questionText,
                                option_a = @optionA,
                                option_b = @optionB,
                                option_c = @optionC,
                                option_d = @optionD,
                                encryption_key = @key,
                                iv = @iv,
                                is_encrypted = 1
                            WHERE question_id = @questionId";

            MySqlCommand cmd = new MySqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@questionText", EncryptString(row["question_text"].ToString(), key, iv));
            cmd.Parameters.AddWithValue("@optionA", EncryptString(row["option_a"].ToString(), key, iv));
            cmd.Parameters.AddWithValue("@optionB", EncryptString(row["option_b"].ToString(), key, iv));
            cmd.Parameters.AddWithValue("@optionC", EncryptString(row["option_c"].ToString(), key, iv));
            cmd.Parameters.AddWithValue("@optionD", EncryptString(row["option_d"].ToString(), key, iv));
            cmd.Parameters.AddWithValue("@key", Convert.ToBase64String(key));
            cmd.Parameters.AddWithValue("@iv", Convert.ToBase64String(iv));
            cmd.Parameters.AddWithValue("@questionId", questionId);

            cmd.ExecuteNonQuery();
        }

        private string EncryptString(string plainText, byte[] key, byte[] iv)
        {
            if (string.IsNullOrEmpty(plainText)) return plainText;

            using (Aes aesAlg = Aes.Create())
            {
                aesAlg.Key = key;
                aesAlg.IV = iv;

                ICryptoTransform encryptor = aesAlg.CreateEncryptor(aesAlg.Key, aesAlg.IV);

                using (MemoryStream msEncrypt = new MemoryStream())
                {
                    using (CryptoStream csEncrypt = new CryptoStream(msEncrypt, encryptor, CryptoStreamMode.Write))
                    {
                        using (StreamWriter swEncrypt = new StreamWriter(csEncrypt))
                        {
                            swEncrypt.Write(plainText);
                        }
                        return Convert.ToBase64String(msEncrypt.ToArray());
                    }
                }
            }
        }
    }
}