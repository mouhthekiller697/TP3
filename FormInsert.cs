using Npgsql;
using System;
using System.Windows.Forms;

namespace TP3
{
    public partial class FormInsert : Form
    {
        string connString = "Host=localhost;Port=5432;Database=postgres;Username=postgres;Password=123";

        public FormInsert()
        {
            InitializeComponent();
            StudentIDInsert.ReadOnly = true;
            StudentIDInsert.Text = "Auto";
        }

        private void SaveButtonInsert_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(FirstNameInsert.Text) || string.IsNullOrWhiteSpace(LastNameInsert.Text))
            {
                MessageBox.Show("First name and Last name are required.");
                return;
            }

            try
            {
                using (var conn = new NpgsqlConnection(connString))
                {
                    conn.Open();
                    string query = "INSERT INTO student (first_name, last_name, birthdate, email, address) VALUES (@fn, @ln, @bd, @em, @ad)";
                    using (var cmd = new NpgsqlCommand(query, conn))
                    {
                        // Unspecified kind ensures compatibility with both Npgsql 4.1 and Npgsql 6+
                        DateTime cleanBirthDate = DateTime.SpecifyKind(BirthDateInsert.Value.Date, DateTimeKind.Unspecified);

                        cmd.Parameters.AddWithValue("fn", FirstNameInsert.Text.Trim());
                        cmd.Parameters.AddWithValue("ln", LastNameInsert.Text.Trim());
                        cmd.Parameters.AddWithValue("bd", cleanBirthDate);
                        cmd.Parameters.AddWithValue("em", EmailInsert.Text.Trim());
                        cmd.Parameters.AddWithValue("ad", AddressInsert.Text.Trim());

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Student inserted successfully.");
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error inserting student: " + ex.Message);
            }
        }
    }
}