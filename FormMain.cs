using Npgsql;
using System;
using System.Data;
using System.Windows.Forms;

namespace TP3
{
    public partial class FormMain : Form
    {
        string connString = "Host=localhost;Port=5432;Database=postgres;Username=postgres;Password=123";

        public FormMain()
        {
            InitializeComponent();
        }

        public void LoadStudents()
        {
            try
            {
                using (var conn = new NpgsqlConnection(connString))
                {
                    conn.Open();
                    // Change 'student_id' to 'id' ONLY if your PostgreSQL table used 'id' instead of 'student_id'
                    string query = "SELECT * FROM student ORDER BY student_id";
                    using (var da = new NpgsqlDataAdapter(query, conn))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        DataGridView67.Columns.Clear();
                        DataGridView67.DataSource = dt;
                        DataGridView67.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                        DataGridView67.MultiSelect = false;
                        DataGridView67.ReadOnly = true;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database connection error: " + ex.Message);
            }
        }

        private void label1_Click(object sender, EventArgs e) { }
        private void label2_Click(object sender, EventArgs e) { }

        private void FormMain_Load(object sender, EventArgs e)
        {
            LoadStudents();
        }

        private void InsertButton_Click(object sender, EventArgs e)
        {
            FormInsert f = new FormInsert();
            if (f.ShowDialog() == DialogResult.OK)
            {
                LoadStudents();
            }
        }

        private void SearchButton_Click(object sender, EventArgs e)
        {
            string searchTerm = SearchText.Text.Trim();

            if (string.IsNullOrEmpty(searchTerm))
            {
                MessageBox.Show("Please enter a name or email to search.");
                return;
            }

            try
            {
                using (var conn = new NpgsqlConnection(connString))
                {
                    conn.Open();
                    string query = @"SELECT * FROM student 
                             WHERE first_name ILIKE @search 
                                OR last_name ILIKE @search 
                                OR email ILIKE @search 
                             ORDER BY student_id";

                    using (var da = new NpgsqlDataAdapter(query, conn))
                    {
                        da.SelectCommand.Parameters.AddWithValue("search", "%" + searchTerm + "%");
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        DataGridView67.DataSource = null;
                        DataGridView67.DataSource = dt;

                        if (dt.Rows.Count == 0)
                        {
                            MessageBox.Show("No records found for: " + searchTerm);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Search error: " + ex.Message);
            }
        }

        private void ModifyButton_Click(object sender, EventArgs e)
        {
            if (DataGridView67.SelectedRows.Count == 0 ||
                DataGridView67.SelectedRows[0].IsNewRow ||
                DataGridView67.SelectedRows[0].Cells[0].Value == null ||
                DataGridView67.SelectedRows[0].Cells[0].Value == DBNull.Value)
            {
                MessageBox.Show("Please select a valid student row to modify.");
                return;
            }

            int id = Convert.ToInt32(DataGridView67.SelectedRows[0].Cells[0].Value);
            StudentModify f = new StudentModify(id);

            if (f.ShowDialog() == DialogResult.OK)
            {
                LoadStudents();
            }
        }

        private void DeleteButton_Click(object sender, EventArgs e)
        {
            if (DataGridView67.SelectedRows.Count == 0 ||
                DataGridView67.SelectedRows[0].IsNewRow ||
                DataGridView67.SelectedRows[0].Cells[0].Value == null ||
                DataGridView67.SelectedRows[0].Cells[0].Value == DBNull.Value)
            {
                MessageBox.Show("Please select a valid student row to delete.");
                return;
            }

            int studentID = Convert.ToInt32(DataGridView67.SelectedRows[0].Cells[0].Value);

            DialogResult result = MessageBox.Show(
                "Do you really want to delete this student?",
                "Confirm Deletion",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (result == DialogResult.Yes)
            {
                try
                {
                    using (var conn = new NpgsqlConnection(connString))
                    {
                        conn.Open();
                        string query = "DELETE FROM student WHERE student_id = @id";
                        using (var cmd = new NpgsqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("id", studentID);
                            cmd.ExecuteNonQuery();
                        }
                    }

                    LoadStudents();
                    MessageBox.Show("Student deleted successfully.");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Delete error: " + ex.Message);
                }
            }
        }

        private void Refresh_Click(object sender, EventArgs e)
        {
            SearchText.Clear();
            LoadStudents();
        }
    }
}