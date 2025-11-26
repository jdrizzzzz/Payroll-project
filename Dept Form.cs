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
    public partial class Dept_Form : Form
    {
        StreamWriter deptWriter;
        StreamReader deptReader;
        public Dept_Form()
        {
            InitializeComponent();
        }

        private void Dept_Form_Load(object sender, EventArgs e)
        {

        }

        private void addDeptButton_Click(object sender, EventArgs e)
        {
            string connectionString = "Data Source=JDRIZ;Initial Catalog=employee;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=True;Application Intent=ReadWrite;Multi Subnet Failover=False";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                string sql = "INSERT INTO dept (DepartmentId, DepartmentName, DepartmentLocation) VALUES (@ParamDeptId, @ParamDeptName, @ParamDeptLocation)";
                SqlCommand command = new SqlCommand(sql, connection);

                command.Parameters.AddWithValue("ParamDeptId", int.Parse(deptIDBox.Text));
                command.Parameters.AddWithValue("ParamDeptName", deptNameBox.Text);
                command.Parameters.AddWithValue("ParamDeptLocation", deptLocationBox.Text);

                command.ExecuteNonQuery();
                connection.Close();

                MessageBox.Show($"Department ID {deptIDBox.Text} inserted successfully!",
                                "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }


        private void searchDeptButton_Click(object sender, EventArgs e)
        {
            string connectionString = "Data Source=JDRIZ;Initial Catalog=employee;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=True;Application Intent=ReadWrite;Multi Subnet Failover=False";
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                string sql = "";
                SqlCommand command = new SqlCommand();
                command.Connection = connection;

                if (!string.IsNullOrWhiteSpace(deptIDBox.Text))
                {
                    sql = "SELECT * FROM dept WHERE DepartmentId = @p";
                    command.Parameters.AddWithValue("@p", int.Parse(deptIDBox.Text));
                }
                else if (!string.IsNullOrWhiteSpace(deptNameBox.Text))
                {
                    sql = "SELECT * FROM dept WHERE DepartmentName = @p";
                    command.Parameters.AddWithValue("@p", deptNameBox.Text);
                }
                else if (!string.IsNullOrWhiteSpace(deptLocationBox.Text))
                {
                    sql = "SELECT * FROM dept WHERE DepartmentLocation = @p";
                    command.Parameters.AddWithValue("@p", deptLocationBox.Text);
                }
                else
                {
                    MessageBox.Show("Please enter a Department ID, Name, or Location.", "Input Needed",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                command.CommandText = sql;
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    deptIDBox.Text = reader["DepartmentId"].ToString();
                    deptNameBox.Text = reader["DepartmentName"].ToString();
                    deptLocationBox.Text = reader["DepartmentLocation"].ToString();

                    MessageBox.Show($"Department {deptIDBox.Text} found successfully!",
                                    "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Department not found.",
                                    "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

                reader.Close();
            }
        }

        private void deleteDeptButton_Click(object sender, EventArgs e)
        {
            string connectionString = "Data Source=JDRIZ;Initial Catalog=employee;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=True;Application Intent=ReadWrite;Multi Subnet Failover=False";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                // Search for the department first
                string selectSql = "SELECT * FROM dept WHERE DepartmentId = @ParamDeptId";
                SqlCommand selectCommand = new SqlCommand(selectSql, connection);
                selectCommand.Parameters.AddWithValue("ParamDeptId", int.Parse(deptIDBox.Text));

                SqlDataReader reader = selectCommand.ExecuteReader();

                if (reader.Read())
                {
                    // Fill the text boxes with department info
                    deptIDBox.Text = reader["DepartmentId"].ToString();
                    deptNameBox.Text = reader["DepartmentName"].ToString();
                    deptLocationBox.Text = reader["DepartmentLocation"].ToString();
                    reader.Close();

                    // Delete the record
                    string deleteSql = "DELETE FROM dept WHERE DepartmentId = @ParamDeptId";
                    SqlCommand deleteCommand = new SqlCommand(deleteSql, connection);
                    deleteCommand.Parameters.AddWithValue("ParamDeptId", int.Parse(deptIDBox.Text));

                    deleteCommand.ExecuteNonQuery();

                    MessageBox.Show($"Department ID {deptIDBox.Text} deleted successfully!",
                                    "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    reader.Close();
                    MessageBox.Show($"Department ID {deptIDBox.Text} not found.",
                                    "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void updateDeptButton_Click(object sender, EventArgs e)
        {
            // Require all fields
            if (string.IsNullOrWhiteSpace(deptIDBox.Text) ||
                string.IsNullOrWhiteSpace(deptNameBox.Text) ||
                string.IsNullOrWhiteSpace(deptLocationBox.Text))
            {
                MessageBox.Show("Please fill in Department ID, Name, and Location before updating.",
                                "Missing Info", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(deptIDBox.Text, out int deptId))
            {
                MessageBox.Show("Department ID must be a number.",
                                "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string connectionString = "Data Source=JDRIZ;Initial Catalog=employee;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=True;Application Intent=ReadWrite;Multi Subnet Failover=False";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                string sql = "UPDATE dept SET DepartmentName=@ParamDeptName, DepartmentLocation=@ParamDeptLocation WHERE DepartmentId=@ParamDeptId";
                using (SqlCommand cmd = new SqlCommand(sql, connection))
                {
                    cmd.Parameters.AddWithValue("ParamDeptId", deptId);
                    cmd.Parameters.AddWithValue("ParamDeptName", deptNameBox.Text.Trim());
                    cmd.Parameters.AddWithValue("ParamDeptLocation", deptLocationBox.Text.Trim());

                    int rows = cmd.ExecuteNonQuery();

                    if (rows > 0)
                    {
                        MessageBox.Show($"Department ID {deptId} updated successfully!",
                                        "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show($"Department ID {deptId} not found.",
                                        "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
            }
        }


    }
}
