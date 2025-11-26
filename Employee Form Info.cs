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
    public partial class Employee_Form_Info : Form
    {
        StreamWriter statWriter;
        StreamReader statReader;
        public Employee_Form_Info()
        {
            InitializeComponent();
        }

        private void Employee_Form_Info_Load(object sender, EventArgs e)
        {

        }

        private void addEmpButton_Click(object sender, EventArgs e)
        {
            //Connect to employee database
            string connectionString = "Data Source=JDRIZ;Initial Catalog=employee;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=True;Application Intent=ReadWrite;Multi Subnet Failover=False";
            SqlConnection connection = new SqlConnection(connectionString);
            connection.Open();

            //Insert to the database table
            string sql = "INSERT INTO employee (employeeid,lname,fname,positionid,hiredate,empssn,deptid,qualid) " + "VALUES (@ParamEmployeeId,@ParamLname,@ParamFname,@ParamPositionId,@ParamHireDate,@ParamEmpSSN,@ParamDeptId,@ParamQualId)";

            SqlCommand command = new SqlCommand(sql, connection);
            command.Parameters.AddWithValue("ParamEmployeeId", int.Parse(empIDBox.Text));
            command.Parameters.AddWithValue("ParamLName", empLNameBox.Text);
            command.Parameters.AddWithValue("ParamFname", empFNameBox.Text);
            command.Parameters.AddWithValue("ParamPositionId", int.Parse(empPIDBox.Text));
            command.Parameters.AddWithValue("ParamHireDate", empHDateBox.Value);
            command.Parameters.AddWithValue("ParamEmpSSN", int.Parse(empSSNBox.Text));
            command.Parameters.AddWithValue("ParamDeptId", int.Parse(empDIDBox.Text));
            command.Parameters.AddWithValue("ParamQualId", int.Parse(empQIDBox.Text));

            command.ExecuteReader();
            connection.Close();

            MessageBox.Show($"Employee ID {empIDBox.Text} inserted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void searchEmpButton_Click(object sender, EventArgs e)
        {
            string connectionString = "Data Source=JDRIZ;Initial Catalog=employee;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=True;Application Intent=ReadWrite;Multi Subnet Failover=False";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                string sql = "SELECT * FROM employee WHERE employeeid = @ParamEmployeeId";
                SqlCommand command = new SqlCommand(sql, connection);
                command.Parameters.AddWithValue("ParamEmployeeId", int.Parse(empIDBox.Text));

                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    empLNameBox.Text = reader["lname"].ToString();
                    empFNameBox.Text = reader["fname"].ToString();
                    empPIDBox.Text = reader["positionid"].ToString();
                    empHDateBox.Value = Convert.ToDateTime(reader["hiredate"]);
                    empSSNBox.Text = reader["empssn"].ToString();
                    empDIDBox.Text = reader["deptid"].ToString();
                    empQIDBox.Text = reader["qualid"].ToString();

                    MessageBox.Show($"Employee ID {reader["employeeid"]} found successfully!",
                                    "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show($"Employee ID {empIDBox.Text} not found.",
                                    "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

                reader.Close();
            }
        }

        private void updateEmpButton_Click(object sender, EventArgs e)
        {
            string connectionString = "Data Source=JDRIZ;Initial Catalog=employee;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=True;Application Intent=ReadWrite;Multi Subnet Failover=False";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                string sql = "UPDATE employee SET lname=@ParamLname, fname=@ParamFname, positionid=@ParamPositionId, hiredate=@ParamHireDate, empssn=@ParamEmpSSN, deptid=@ParamDeptId, qualid=@ParamQualId WHERE employeeid=@ParamEmployeeId";
                SqlCommand command = new SqlCommand(sql, connection);

                command.Parameters.AddWithValue("ParamEmployeeId", int.Parse(empIDBox.Text));
                command.Parameters.AddWithValue("ParamLname", empLNameBox.Text);
                command.Parameters.AddWithValue("ParamFName", empFNameBox.Text);
                command.Parameters.AddWithValue("ParamPositionId", int.Parse(empPIDBox.Text));
                command.Parameters.AddWithValue("ParamHireDate", empHDateBox.Value);
                command.Parameters.AddWithValue("ParamEmpSSN", int.Parse(empSSNBox.Text));
                command.Parameters.AddWithValue("ParamDeptId", int.Parse(empDIDBox.Text));
                command.Parameters.AddWithValue("ParamQualId", int.Parse(empQIDBox.Text));

                int rows = command.ExecuteNonQuery();
                connection.Close();

                if (rows > 0)
                    MessageBox.Show($"Employee ID {empIDBox.Text} updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                else
                    MessageBox.Show($"Employee ID {empIDBox.Text} not found.", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void deleteEmpButton_Click(object sender, EventArgs e)
        {
            string connectionString = "Data Source=JDRIZ;Initial Catalog=employee;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=True;Application Intent=ReadWrite;Multi Subnet Failover=False";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                //Find employee and fill the form
                string selectSql = "SELECT * FROM employee WHERE employeeid = @ParamEmployeeId";
                using (SqlCommand selectCmd = new SqlCommand(selectSql, connection))
                {
                    selectCmd.Parameters.AddWithValue("ParamEmployeeId", int.Parse(empIDBox.Text));
                    using (SqlDataReader reader = selectCmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            empLNameBox.Text = reader["lname"].ToString();
                            empFNameBox.Text = reader["fname"].ToString();
                            empPIDBox.Text = reader["positionid"].ToString();
                            empHDateBox.Value = Convert.ToDateTime(reader["hiredate"]);
                            empSSNBox.Text = reader["empssn"].ToString();
                            empDIDBox.Text = reader["deptid"].ToString();
                            empQIDBox.Text = reader["qualid"].ToString();
                        }
                        else
                        {
                            MessageBox.Show($"Employee ID {empIDBox.Text} not found.",
                                            "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }
                }

                //Delete the employee
                string deleteSql = "DELETE FROM employee WHERE employeeid = @ParamEmployeeId";
                using (SqlCommand deleteCmd = new SqlCommand(deleteSql, connection))
                {
                    deleteCmd.Parameters.AddWithValue("ParamEmployeeId", int.Parse(empIDBox.Text));
                    int rows = deleteCmd.ExecuteNonQuery();

                    if (rows > 0)
                    {
                        MessageBox.Show($"Employee ID {empIDBox.Text} deleted successfully!",
                                        "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show($"Employee ID {empIDBox.Text} not found.",
                                        "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
            }
        }

    }
}
