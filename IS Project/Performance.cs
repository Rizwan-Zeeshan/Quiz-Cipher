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
using System.Windows.Forms.DataVisualization.Charting;

namespace IS_Project
{
    public partial class Performance : Form
    {
        public Performance()
        {
            InitializeComponent();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void displaybtn_Click(object sender, EventArgs e)
        {
            string connectionString = "server=localhost;user=root;password=Rizwan123;database=isdb;";
            var resultList = new List<dynamic>();

            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                connection.Open();

                // Get all distinct student + quiz combinations
                string submissionQuery = @"
            SELECT DISTINCT student_username, quiz_id
            FROM quiz_submissions";

                MySqlCommand submissionCmd = new MySqlCommand(submissionQuery, connection);

                var allSubmissions = new List<(string username, int quizId)>();
                using (var reader = submissionCmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string uname = reader["student_username"].ToString();
                        int qid = Convert.ToInt32(reader["quiz_id"]);
                        allSubmissions.Add((uname, qid));
                    }
                }

                foreach (var (username, quizId) in allSubmissions)
                {
                    // Get student answers
                    var studentAnswers = new Dictionary<int, string>();
                    string studentAnsQuery = @"
                SELECT question_number, selected_option
                FROM quiz_submissions
                WHERE quiz_id = @quizId AND student_username = @username";

                    MySqlCommand studentCmd = new MySqlCommand(studentAnsQuery, connection);
                    studentCmd.Parameters.AddWithValue("@quizId", quizId);
                    studentCmd.Parameters.AddWithValue("@username", username);

                    using (var reader = studentCmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int qnum = Convert.ToInt32(reader["question_number"]);
                            string selected = reader["selected_option"].ToString();
                            studentAnswers[qnum] = selected;
                        }
                    }

                    // Get correct options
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
                        {
                            correctOptions.Add(reader["correct_option"].ToString());
                        }
                    }

                    int correctAnswers = 0;
                    for (int i = 0; i < correctOptions.Count; i++)
                    {
                        int qnum = i + 1;
                        if (studentAnswers.ContainsKey(qnum) &&
                            studentAnswers[qnum] == correctOptions[i])
                        {
                            correctAnswers++;
                        }
                    }

                    int marks = correctAnswers * 5; 

                    resultList.Add(new { Quiz_ID = quizId, Username = username, Marks = marks });
                }

                dataGridView1.DataSource = resultList.OrderBy(r => r.Quiz_ID).ToList();
                chart1.Series.Clear();
                chart1.ChartAreas[0].Area3DStyle.Enable3D = true;

                Series series = new Series
                {
                    Name = "QuizPerformance",
                    IsValueShownAsLabel = true,
                    ChartType = SeriesChartType.Pie
                };

                // Calculate total marks per quiz
                var quizGrouped = resultList.GroupBy(r => r.Quiz_ID)
                    .Select(g => new {
                        QuizId = g.Key,
                        TotalMarks = g.Sum(x => x.Marks)
                    });

                foreach (var item in quizGrouped)
                {
                    series.Points.AddXY("Quiz " + item.QuizId, item.TotalMarks);
                }

                chart1.Series.Add(series);

            }
        }
    }
}

