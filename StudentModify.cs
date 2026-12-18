using Npgsql;
using System;
using System.Globalization;
using System.Windows.Forms;

namespace TP3
{
    public partial class StudentModify : Form
    {
        string connString = "Host=localhost;Port=5432;Database=postgres;Username=postgres;Password=123";
        private int _studentID;

        public StudentModify()
        {
            InitializeComponent();
        }

        public StudentModify(int studentID) : this()
        {
            _studentID = studentID;
            StudentIDModify.ReadOnly = true;
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            if (_studentID <= 0)
                return;

            try
            {
                using (var conn = new NpgsqlConnection(connString))
                {
                    conn.Open();
                    string query = "SELECT * FROM student WHERE student_id = @Student_ID";
                    using (var cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("Student_ID", _studentID);

                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                StudentIDModify.Text = reader[0].ToString();
                                FirstNameModify.Text = reader["first_name"].ToString();
                                LastNameModify.Text = reader["last_name"].ToString();

                                if (reader["birthdate"] != DBNull.Value)
                                {
                                    DateTime dob = Convert.ToDateTime(reader["birthdate"]);
                                    BirthDateModify.Text = dob.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
                                }

                                EmailModify.Text = reader["email"].ToString();
                                AddressModify.Text = reader["address"].ToString();
                            }
                            else
                            {
                                MessageBox.Show("Student record not found in the database.");
                                this.Close();
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading student: " + ex.Message);
                this.Close();
            }
        }

        private void SaveModify_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(FirstNameModify.Text) || string.IsNullOrWhiteSpace(LastNameModify.Text))
            {
                MessageBox.Show("First name and Last name cannot be empty.");
                return;
            }

            int id;
            if (!int.TryParse(StudentIDModify.Text, out id))
            {
                MessageBox.Show("Invalid Student ID.");
                return;
            }

            string[] formats = { "dd/MM/yyyy", "d/M/yyyy", "dd/M/yyyy", "d/MM/yyyy" };
            DateTime birthDate;
            if (!DateTime.TryParseExact(
                BirthDateModify.Text.Trim(),
                formats,
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out birthDate))
            {
                MessageBox.Show("Please enter a valid date in dd/MM/yyyy format (e.g. 22/10/2005).");
                return;
            }

            try
            {
                using (var conn = new NpgsqlConnection(connString))
                {
                    conn.Open();
                    string query = @"UPDATE student SET 
                                     first_name = @fn, 
                                     last_name = @ln, 
                                     birthdate = @bd, 
                                     email = @em, 
                                     address = @ad 
                                     WHERE student_id = @id";

                    using (var cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("id", id);
                        cmd.Parameters.AddWithValue("fn", FirstNameModify.Text.Trim());
                        cmd.Parameters.AddWithValue("ln", LastNameModify.Text.Trim());
                        cmd.Parameters.AddWithValue("bd", birthDate.Date);
                        cmd.Parameters.AddWithValue("em", EmailModify.Text.Trim());
                        cmd.Parameters.AddWithValue("ad", AddressModify.Text.Trim());

                        int rowsAffected = cmd.ExecuteNonQuery();
                        if (rowsAffected == 0)
                        {
                            MessageBox.Show("Update failed: Student ID not found.");
                            return;
                        }
                    }
                }

                MessageBox.Show("Record updated successfully.");
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating student: " + ex.Message);
            }
        }
    }
}