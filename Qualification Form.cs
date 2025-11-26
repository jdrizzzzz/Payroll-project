using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.PortableExecutable;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lab4Payroll
{

    public partial class Qualification_Form : Form
    {
        StreamWriter qualWriter;
        StreamReader qualReader;
        public Qualification_Form()
        {
            InitializeComponent();
        }



        private void addQualButton_Click(object sender, EventArgs e)
        {
            string connectionString = "Data Source=JDRIZ;Initial Catalog=employee;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=True;Application Intent=ReadWrite;Multi Subnet Failover=False";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                string sql = "INSERT INTO qualification (QualId, QualDesc) VALUES (@ParamQualId, @ParamQualDesc)";
                SqlCommand command = new SqlCommand(sql, connection);

                command.Parameters.AddWithValue("ParamQualId", int.Parse(QualIDBox.Text));
                command.Parameters.AddWithValue("ParamQualDesc", QualDescBox.Text);

                command.ExecuteNonQuery();
                connection.Close();

                MessageBox.Show($"Qualification ID {QualIDBox.Text} inserted successfully!",
                                "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }


        private void searchQualButton_Click(object sender, EventArgs e)
        {
            string connectionString = "Data Source=JDRIZ;Initial Catalog=employee;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=True;Application Intent=ReadWrite;Multi Subnet Failover=False";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                string sql = "";
                SqlCommand command = new SqlCommand();
                command.Connection = connection;

                if (!string.IsNullOrWhiteSpace(QualIDBox.Text))
                {
                    sql = "SELECT * FROM qualification WHERE QualId = @p";
                    command.Parameters.AddWithValue("@p", int.Parse(QualIDBox.Text));
                }
                else if (!string.IsNullOrWhiteSpace(QualDescBox.Text))
                {
                    sql = "SELECT * FROM qualification WHERE QualDesc = @p";
                    command.Parameters.AddWithValue("@p", QualDescBox.Text);
                }
                else
                {
                    MessageBox.Show("Please enter a Qualification ID or Description to search.",
                                    "Input Needed", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                command.CommandText = sql;
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    QualIDBox.Text = reader["QualId"].ToString();
                    QualDescBox.Text = reader["QualDesc"].ToString();

                    MessageBox.Show($"Qualification ID {QualIDBox.Text} found successfully!",
                                    "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Qualification not found.",
                                    "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

                reader.Close();
            }
        }

        private void upQualButton_Click(object sender, EventArgs e)
        {
            // Make sure both boxes are filled
            if (string.IsNullOrWhiteSpace(QualIDBox.Text) || string.IsNullOrWhiteSpace(QualDescBox.Text))
            {
                MessageBox.Show("Please fill in both Qualification ID and Description before updating.",
                                "Missing Info", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(QualIDBox.Text, out int qualId))
            {
                MessageBox.Show("Qualification ID must be a number.",
                                "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string connectionString = "Data Source=JDRIZ;Initial Catalog=employee;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=True;Application Intent=ReadWrite;Multi Subnet Failover=False";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                string sql = "UPDATE qualification SET QualDesc = @ParamQualDesc WHERE QualId = @ParamQualId";
                SqlCommand command = new SqlCommand(sql, connection);
                command.Parameters.AddWithValue("ParamQualId", qualId);
                command.Parameters.AddWithValue("ParamQualDesc", QualDescBox.Text.Trim());

                int rows = command.ExecuteNonQuery();
                connection.Close();

                if (rows > 0)
                {
                    MessageBox.Show($"Qualification ID {qualId} updated successfully!",
                                    "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show($"Qualification ID {qualId} not found.",
                                    "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void delQualButton_Click(object sender, EventArgs e)
        {
            // Make sure Qualification ID is filled
            if (string.IsNullOrWhiteSpace(QualIDBox.Text))
            {
                MessageBox.Show("Please enter a Qualification ID before deleting.",
                                "Missing Info", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(QualIDBox.Text, out int qualId))
            {
                MessageBox.Show("Qualification ID must be a number.",
                                "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string connectionString = "Data Source=JDRIZ;Initial Catalog=employee;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=True;Application Intent=ReadWrite;Multi Subnet Failover=False";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                string sql = "DELETE FROM qualification WHERE QualId = @ParamQualId";
                SqlCommand command = new SqlCommand(sql, connection);
                command.Parameters.AddWithValue("ParamQualId", qualId);

                int rows = command.ExecuteNonQuery();
                connection.Close();

                if (rows > 0)
                {
                    MessageBox.Show($"Qualification ID {qualId} deleted successfully!",
                                    "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show($"Qualification ID {qualId} not found.",
                                    "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

    }
}
