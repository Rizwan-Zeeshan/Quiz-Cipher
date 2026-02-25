using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace IS_Project
{
    public partial class QuizResult : Form
    {
       

        public QuizResult()
        {
            InitializeComponent();
        }



        private void displaybtn_Click(object sender, EventArgs e)
        {
            string username = Session.LoggedInUsername;
            string connectionString = "server=localhost;user=root;password=Rizwan123;database=isdb;";
            var resultList = new List<dynamic>();

            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                connection.Open();

                string quizIdsQuery = @"
            SELECT DISTINCT quiz_id
            FROM quiz_submissions
            WHERE student_username = @username";

                MySqlCommand quizCmd = new MySqlCommand(quizIdsQuery, connection);
                quizCmd.Parameters.AddWithValue("@username", username);

                var quizIds = new List<int>();
                using (var reader = quizCmd.ExecuteReader())
                {
                    while (reader.Read())
                        quizIds.Add(Convert.ToInt32(reader["quiz_id"]));
                }

                foreach (int quizId in quizIds)
                {
                    var studentAnswers = new Dictionary<int, string>();
                    string studentQuery = @"
                SELECT question_number, selected_option
                FROM quiz_submissions
                WHERE quiz_id = @quizId AND student_username = @username
                ORDER BY question_number";

                    MySqlCommand studentCmd = new MySqlCommand(studentQuery, connection);
                    studentCmd.Parameters.AddWithValue("@quizId", quizId);
                    studentCmd.Parameters.AddWithValue("@username", username);

                    using (var reader = studentCmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int qNum = Convert.ToInt32(reader["question_number"]);
                            string selected = reader["selected_option"].ToString();
                            studentAnswers[qNum] = selected;
                        }
                    }

                    var correctOptions = new List<string>();
                    string correctQuery = @"
                SELECT correct_option
                FROM questions
                WHERE quiz_id = @quizId
                ORDER BY question_id";

                    MySqlCommand correctCmd = new MySqlCommand(correctQuery, connection);
                    correctCmd.Parameters.AddWithValue("@quizId", quizId);

                    using (var reader = correctCmd.ExecuteReader())
                    {
                        while (reader.Read())
                            correctOptions.Add(reader["correct_option"].ToString());
                    }

                    int correctAnswers = 0;
                    for (int i = 0; i < correctOptions.Count; i++)
                    {
                        int questionNumber = i + 1;
                        if (studentAnswers.ContainsKey(questionNumber) &&
                            studentAnswers[questionNumber] == correctOptions[i])
                        {
                            correctAnswers++;
                        }
                    }

                    int marks = correctAnswers == 1 ? 5 :
                                correctAnswers == 2 ? 10 : 0;

                    resultList.Add(new { Quiz_ID = quizId, Marks = marks });
                }

                dgv1.DataSource = resultList.OrderBy(r => r.Quiz_ID).ToList(); 

                dgv1.Columns[0].HeaderText = "Quiz ID";
                dgv1.Columns[1].HeaderText = "Marks Obtained";
                dgv1.Columns[0].Width = 120;
                dgv1.Columns[1].Width = 150;
                dgv1.ReadOnly = true;
                dgv1.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 10, System.Drawing.FontStyle.Bold);
                dgv1.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 10);
                dgv1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            }
        }



    }
}