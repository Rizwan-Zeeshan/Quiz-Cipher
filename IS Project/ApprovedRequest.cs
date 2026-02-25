using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Windows.Forms;

namespace IS_Project
{
    public partial class ApprovedRequest : Form
    {
        public ApprovedRequest()
        {
            InitializeComponent();

            comboBox1.Items.AddRange(new object[] { "Pending", "Approved", "Rejected" });

            LoadRequests();
        }

        private void LoadRequests()
        {
            string connectionString = "server=localhost;user=root;password=Rizwan123;database=isdb";

            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    string query = "SELECT * FROM quiz_retake_requests WHERE teacher_username = @teacher";
                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    {
                        string username = Session.LoggedInUsername;
                        command.Parameters.AddWithValue("@teacher", username);

                        using (MySqlDataAdapter adapter = new MySqlDataAdapter(command))
                        {
                            DataTable table = new DataTable();
                            adapter.Fill(table);
                            dataGridView1.DataSource = table;
                        }
                    }
                }
                catch (MySqlException ex)
                {
                    MessageBox.Show("Error loading requests: " + ex.Message);
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Select a request first.");
                return;
            }

            int requestId = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["request_id"].Value);
            string status = comboBox1.Text;
            DateTime retakeDate = dateTimePicker1.Value.Date;
            TimeSpan retakeTime = dateTimePicker2.Value.TimeOfDay;

            string connectionString = "server=localhost;user=root;password=Rizwan123;database=isdb";

            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                try
                {
                    connection.Open();

                    string updateQuery = "UPDATE quiz_retake_requests SET status = @status, retake_date = @date, retake_time = @time WHERE request_id = @id";
                    MySqlCommand cmd = new MySqlCommand(updateQuery, connection);
                    cmd.Parameters.AddWithValue("@status", status);
                    cmd.Parameters.AddWithValue("@date", retakeDate);
                    cmd.Parameters.AddWithValue("@time", retakeTime);
                    cmd.Parameters.AddWithValue("@id", requestId);

                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Request updated.");
                    LoadRequests();
                }
                catch (MySqlException ex)
                {
                    MessageBox.Show("Error updating request: " + ex.Message);
                }
            }
        }
    }
}