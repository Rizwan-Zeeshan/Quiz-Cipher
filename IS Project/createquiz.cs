using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace IS_Project
{
    public partial class lblquestion : Form
    {
        public lblquestion()
        {
            InitializeComponent();
            dateTimePicker1.Format = DateTimePickerFormat.Short;
            dateTimePicker2.Format = DateTimePickerFormat.Time;
            dateTimePicker2.ShowUpDown = true;
            InitializeRadioButtonGroups();
        }

        private void InitializeRadioButtonGroups()
        {
            var group1 = new List<RadioButton> { arb, brb, crb, drb };
            SetupRadioButtonGroup(group1);

            var group2 = new List<RadioButton> { radioButton4, radioButton3, radioButton2, radioButton1 };
            SetupRadioButtonGroup(group2);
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
                            if (otherRadio != clickedRadio)
                            {
                                otherRadio.Checked = false;
                            }
                        }
                    }
                };
            }
        }

        private void createquizbtn_Click(object sender, EventArgs e)
        {
            string quizNumberText = quiznotb.Text.Trim();
            int totalMarks;

            if (!int.TryParse(quizNumberText, out int quizNumber) ||
                !int.TryParse(totalmarkstb.Text.Trim(), out totalMarks))
            {
                MessageBox.Show("Please enter valid quiz number and total marks.");
                return;
            }

            bool question1Answered = arb.Checked || brb.Checked || crb.Checked || drb.Checked;
            bool question2Answered = radioButton4.Checked || radioButton3.Checked || radioButton2.Checked || radioButton1.Checked;

            if (!question1Answered || !question2Answered)
            {
                MessageBox.Show("Please select correct answers for both questions.");
                return;
            }

            DateTime quizDate = dateTimePicker1.Value.Date;
            TimeSpan quizTime = dateTimePicker2.Value.TimeOfDay;
            DateTime quizDateTime = quizDate.Add(quizTime);

            string connectionString = "server=localhost;user=root;password=Rizwan123;database=isdb";

            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                try
                {
                    connection.Open();

                    string quizQuery = @"INSERT INTO quizzes (quiz_id, quiz_number, quiz_date, quiz_time, total_marks) 
                     VALUES (@quizId, @quizNumber, @quizDate, @quizTime, @totalMarks)";
                    MySqlCommand quizCmd = new MySqlCommand(quizQuery, connection);
                    quizCmd.Parameters.AddWithValue("@quizId", quizNumber); 
                    quizCmd.Parameters.AddWithValue("@quizNumber", quizNumber);
                    quizCmd.Parameters.AddWithValue("@quizDate", quizDate);
                    quizCmd.Parameters.AddWithValue("@quizTime", quizTime);
                    quizCmd.Parameters.AddWithValue("@totalMarks", totalMarks);
                    quizCmd.ExecuteNonQuery();

                    long quizId = quizNumber; 

                    string correctAnswer1 = "";
                    if (arb.Checked) correctAnswer1 = "A";
                    else if (brb.Checked) correctAnswer1 = "B";
                    else if (crb.Checked) correctAnswer1 = "C";
                    else if (drb.Checked) correctAnswer1 = "D";

                    if (!InsertQuestion(connection, quizId,
                        textBox3.Text.Trim(),
                        textBox4.Text.Trim(),
                        textBox5.Text.Trim(),
                        textBox1.Text.Trim(),
                        textBox2.Text.Trim(),
                        correctAnswer1))
                    {
                        return;
                    }

                    string correctAnswer2 = "";
                    if (radioButton4.Checked) correctAnswer2 = "A";
                    else if (radioButton3.Checked) correctAnswer2 = "B";
                    else if (radioButton2.Checked) correctAnswer2 = "C";
                    else if (radioButton1.Checked) correctAnswer2 = "D";

                    if (!InsertQuestion(connection, quizId,
                        textBox8.Text.Trim(),
                        textBox7.Text.Trim(),
                        textBox6.Text.Trim(),
                        textBox10.Text.Trim(),
                        textBox9.Text.Trim(),
                        correctAnswer2))
                    {
                        return;
                    }

                    MessageBox.Show("Quiz and all questions added successfully!");
                    ClearForm();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }

        private bool InsertQuestion(MySqlConnection connection, long quizId,
                                  string questionText, string optionA,
                                  string optionB, string optionC, string optionD,
                                  string correctOption)
        {
            if (string.IsNullOrWhiteSpace(questionText) ||
                string.IsNullOrWhiteSpace(optionA) ||
                string.IsNullOrWhiteSpace(optionB) ||
                string.IsNullOrWhiteSpace(optionC) ||
                string.IsNullOrWhiteSpace(optionD))
            {
                MessageBox.Show("Please fill all the question and option fields for all questions.");
                return false;
            }

            string questionQuery = @"INSERT INTO questions 
                (quiz_id, question_text, option_a, option_b, option_c, option_d, correct_option) 
                VALUES (@quizId, @questionText, @a, @b, @c, @d, @correct)";

            MySqlCommand questionCmd = new MySqlCommand(questionQuery, connection);
            questionCmd.Parameters.AddWithValue("@quizId", quizId);
            questionCmd.Parameters.AddWithValue("@questionText", questionText);
            questionCmd.Parameters.AddWithValue("@a", optionA);
            questionCmd.Parameters.AddWithValue("@b", optionB);
            questionCmd.Parameters.AddWithValue("@c", optionC);
            questionCmd.Parameters.AddWithValue("@d", optionD);
            questionCmd.Parameters.AddWithValue("@correct", correctOption);
            questionCmd.ExecuteNonQuery();

            return true;
        }

        private void ClearForm()
        {
            quiznotb.Clear();
            totalmarkstb.Clear();
            textBox3.Clear();
            textBox4.Clear();
            textBox5.Clear();
            textBox1.Clear();
            textBox2.Clear();
            textBox6.Clear();
            textBox7.Clear();
            textBox8.Clear();
            textBox9.Clear();
            textBox10.Clear();

            arb.Checked = false;
            brb.Checked = false;
            crb.Checked = false;
            drb.Checked = false;
            radioButton1.Checked = false;
            radioButton2.Checked = false;
            radioButton3.Checked = false;
            radioButton4.Checked = false;

            dateTimePicker1.Value = DateTime.Now;
            dateTimePicker2.Value = DateTime.Now;
        }
    }
}