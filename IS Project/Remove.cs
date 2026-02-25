using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Windows.Forms;

namespace IS_Project
{
    public partial class Remove : Form
    {
        public Remove()
        {
            InitializeComponent();
            LoadStudents(); 
        }

        private void LoadStudents()
        {
            string connectionString = "server=localhost;user=root;password=Rizwan123;database=isdb";

            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    string query = "SELECT id, username, password, role FROM users WHERE role = 'student'";

                    MySqlDataAdapter adapter = new MySqlDataAdapter(query, connection);
                    DataTable table = new DataTable();
                    adapter.Fill(table);

                    dataGridView1.DataSource = table;
                    dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                }
                catch (MySqlException ex)
                {
                    MessageBox.Show("Error loading students: " + ex.Message);
                }
            }
        }

        private void removestudentbtn_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a student to remove.");
                return;
            }

            string username = dataGridView1.SelectedRows[0].Cells["username"].Value.ToString();
            string connectionString = "server=localhost;user=root;password=Rizwan123;database=isdb";

            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                try
                {
                    connection.Open();

                    string deleteQuery = "DELETE FROM users WHERE username = @username AND role = 'student'";
                    MySqlCommand deleteCmd = new MySqlCommand(deleteQuery, connection);
                    deleteCmd.Parameters.AddWithValue("@username", username);
                    deleteCmd.ExecuteNonQuery();

                    MessageBox.Show("Student removed successfully.");

                    LoadStudents(); 
                }
                catch (MySqlException ex)
                {
                    MessageBox.Show("Database Error: " + ex.Message);
                }
            }
        }
    }
}
