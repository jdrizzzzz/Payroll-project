using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Formats.Tar;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lab4Payroll
{
    public partial class Position_Form : Form
    {
        StreamWriter posWriter;
        StreamReader posReader;
        public Position_Form()
        {
            InitializeComponent();
        }

        private void addPosButton_Click(object sender, EventArgs e)
        {
            string connectionString = "Data Source=JDRIZ;Initial Catalog=employee;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=True;Application Intent=ReadWrite;Multi Subnet Failover=False";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                string sql = "INSERT INTO Position (PositionId, PosDesc) VALUES (@ParamPosId, @ParamPosDesc)";
                SqlCommand command = new SqlCommand(sql, connection);

                command.Parameters.AddWithValue("ParamPosId", int.Parse(PosIDBox.Text));
                command.Parameters.AddWithValue("ParamPosDesc", PosDescBox.Text);

                command.ExecuteNonQuery();
                connection.Close();

                MessageBox.Show($"Position ID {PosIDBox.Text} inserted successfully!",
                                "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }


        private void searchPosButton_Click(object sender, EventArgs e)
        {
            string connectionString = "Data Source=JDRIZ;Initial Catalog=employee;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=True;Application Intent=ReadWrite;Multi Subnet Failover=False";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                string sql = "";
                SqlCommand command = new SqlCommand();
                command.Connection = connection;

                if (!string.IsNullOrWhiteSpace(PosIDBox.Text))
                {
                    sql = "SELECT * FROM Position WHERE PositionId = @p";
                    command.Parameters.AddWithValue("@p", int.Parse(PosIDBox.Text));
                }
                else if (!string.IsNullOrWhiteSpace(PosDescBox.Text))
                {
                    sql = "SELECT * FROM Position WHERE PosDesc = @p";
                    command.Parameters.AddWithValue("@p", PosDescBox.Text);
                }
                else
                {
                    MessageBox.Show("Please enter a Position ID or Description to search.",
                                    "Input Needed", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                command.CommandText = sql;
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    PosIDBox.Text = reader["PositionId"].ToString();
                    PosDescBox.Text = reader["PosDesc"].ToString();

                    MessageBox.Show($"Position ID {PosIDBox.Text} found successfully!",
                                    "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Position not found.",
                                    "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

                reader.Close();
            }
        }

        private void upPosButton_Click(object sender, EventArgs e)
        {
            // Make sure both boxes are filled
            if (string.IsNullOrWhiteSpace(PosIDBox.Text) || string.IsNullOrWhiteSpace(PosDescBox.Text))
            {
                MessageBox.Show("Please fill in both Position ID and Description before updating.",
                                "Missing Info", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(PosIDBox.Text, out int posId))
            {
                MessageBox.Show("Position ID must be a number.",
                                "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string connectionString = "Data Source=JDRIZ;Initial Catalog=employee;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=True;Application Intent=ReadWrite;Multi Subnet Failover=False";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                string sql = "UPDATE Position SET PosDesc = @ParamPosDesc WHERE PositionId = @ParamPosId";
                SqlCommand command = new SqlCommand(sql, connection);
                command.Parameters.AddWithValue("ParamPosId", posId);
                command.Parameters.AddWithValue("ParamPosDesc", PosDescBox.Text.Trim());

                int rows = command.ExecuteNonQuery();
                connection.Close();

                if (rows > 0)
                {
                    MessageBox.Show($"Position ID {posId} updated successfully!",
                                    "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show($"Position ID {posId} not found.",
                                    "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void delPosButton_Click(object sender, EventArgs e)
        {
            // Make sure Position ID is filled
            if (string.IsNullOrWhiteSpace(PosIDBox.Text))
            {
                MessageBox.Show("Please enter a Position ID before deleting.",
                                "Missing Info", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(PosIDBox.Text, out int posId))
            {
                MessageBox.Show("Position ID must be a number.",
                                "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string connectionString = "Data Source=JDRIZ;Initial Catalog=employee;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=True;Application Intent=ReadWrite;Multi Subnet Failover=False";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                string sql = "DELETE FROM Position WHERE PositionId = @ParamPosId";
                SqlCommand command = new SqlCommand(sql, connection);
                command.Parameters.AddWithValue("ParamPosId", posId);

                int rows = command.ExecuteNonQuery();
                connection.Close();

                if (rows > 0)
                {
                    MessageBox.Show($"Position ID {posId} deleted successfully!",
                                    "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show($"Position ID {posId} not found.",
                                    "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

    }
}
