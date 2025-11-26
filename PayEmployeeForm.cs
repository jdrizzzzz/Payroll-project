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
    public partial class PayEmployeeForm : Form
    {
        StreamReader searchEmployeeReader;
        StreamWriter employeeWriter;
        public PayEmployeeForm()
        {
            InitializeComponent();
        }

        private void PayEmployeeForm_Load(object sender, EventArgs e)
        {

        }

        private void resetButton_Click(object sender, EventArgs e)
        {
            PempIDBox.Clear();
            PempFNameBox.Clear();
            PempLNameBox.Clear();
            PempSSNBox.Clear();
            PempHDateBox.Format = DateTimePickerFormat.Custom;
            PempHDateBox.CustomFormat = " ";
            PempPIDBox.Clear();
            PempQIDBox.Clear();
            PempDIDBox.Clear();
            PempYearBox.Clear();
            PempWHourBox.Clear();
            PempRHourBox.Clear();
            TotIncomeBox.Clear();
            TotNetBox.Clear();
            PempMonthComboBox.Items.Clear();
        }

        private void caclButton_Click(object sender, EventArgs e)
        {
            // Quick inputs
            if (!int.TryParse(PempIDBox.Text, out int empId)) return;
            if (!int.TryParse(PempYearBox.Text, out int year)) return;
            string month = PempMonthComboBox.Text.Trim();
            if (!int.TryParse(PempWHourBox.Text, out int nhhr)) return;
            if (!double.TryParse(PempRHourBox.Text, out double hRate)) return;

            // Totals
            double total = Math.Round(nhhr * hRate, 2);

            // Pull % rates
            double prv = 0, fed = 0, qpip = 0, ei = 0, qpp = 0, unionD = 0;
            string cs = "Data Source=JDRIZ;Initial Catalog=employee;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=True;Application Intent=ReadWrite;Multi Subnet Failover=False";

            using (var conn = new SqlConnection(cs))
            {
                conn.Open();

                using (var cmd = new SqlCommand(
                    "SELECT ItemPay_No, ItemPay_Rate FROM ItemPay WHERE ItemPay_No IN (200,201,202,203,204,205)", conn))
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        int no = (int)r["ItemPay_No"];
                        double rate = Convert.ToDouble(r["ItemPay_Rate"]);
                        if (no == 200) prv = rate;
                        if (no == 201) fed = rate;
                        if (no == 202) qpip = rate;
                        if (no == 203) ei = rate;
                        if (no == 204) qpp = rate;
                        if (no == 205) unionD = rate;
                    }
                }

                // Deductions + net
                double dPrv = Math.Round(total * prv / 100.0, 2);
                double dFed = Math.Round(total * fed / 100.0, 2);
                double dQpip = Math.Round(total * qpip / 100.0, 2);
                double dEi = Math.Round(total * ei / 100.0, 2);
                double dQpp = Math.Round(total * qpp / 100.0, 2);
                double dUnion = Math.Round(total * unionD / 100.0, 2);
                double net = Math.Round(total - (dPrv + dFed + dQpip + dEi + dQpp + dUnion), 2);

                TotIncomeBox.Text = total.ToString("0.00");
                TotNetBox.Text = net.ToString("0.00");

                // Upsert behavior: clear existing set
                using (var del = new SqlCommand(
                    "DELETE FROM EmpPayDetail WHERE EmployeeId=@e AND ItemPay_Month=@m AND ItemPay_Year=@y", conn))
                {
                    del.Parameters.AddWithValue("@e", empId);
                    del.Parameters.AddWithValue("@m", month);
                    del.Parameters.AddWithValue("@y", year);
                    del.ExecuteNonQuery();
                }

                // Insert helper
                const string insSql = @"INSERT INTO EmpPayDetail
            (EmployeeId, ItemPay_No, ItemPay_Nh, ItemPay_Rate, ItemPay_Amount, ItemPay_Month, ItemPay_Year)
            VALUES (@e,@no,@nh,@rate,@amt,@m,@y)";

                void Add(int no, double rate, double amt)
                {
                    using var ins = new SqlCommand(insSql, conn);
                    ins.Parameters.AddWithValue("@e", empId);
                    ins.Parameters.AddWithValue("@no", no);
                    ins.Parameters.AddWithValue("@nh", nhhr);
                    ins.Parameters.AddWithValue("@rate", rate);
                    ins.Parameters.AddWithValue("@amt", amt);
                    ins.Parameters.AddWithValue("@m", month);
                    ins.Parameters.AddWithValue("@y", year);
                    ins.ExecuteNonQuery();
                }

                // 8 rows
                Add(100, hRate, total);
                Add(101, hRate, net);
                Add(200, prv, dPrv);    // store % in rate or the % value itself? Using % value in Amount calc; rate column here can hold the % or leave as-is
                Add(201, fed, dFed);
                Add(202, qpip, dQpip);
                Add(203, ei, dEi);
                Add(204, qpp, dQpp);
                Add(205, unionD, dUnion);
            }
        }


        private void SearchEmpButton_Click(object sender, EventArgs e)
        {
            string connectionString = "Data Source=JDRIZ;Initial Catalog=employee;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=True;Application Intent=ReadWrite;Multi Subnet Failover=False";

            string idInput = PempIDBox.Text.Trim();
            string fNameInput = PempFNameBox.Text.Trim();
            string lNameInput = PempLNameBox.Text.Trim();
            string ssnInput = PempSSNBox.Text.Trim();

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                // Build a flexible search query
                string sql = @"SELECT TOP 1 * FROM employee 
                       WHERE (employeeid = @id)
                          OR (empssn = @ssn)
                          OR (fname = @fname AND lname = @lname)";

                SqlCommand command = new SqlCommand(sql, connection);

                // Parameters (safe even if boxes are empty)
                command.Parameters.AddWithValue("@id", string.IsNullOrWhiteSpace(idInput) ? (object)DBNull.Value : idInput);
                command.Parameters.AddWithValue("@ssn", string.IsNullOrWhiteSpace(ssnInput) ? (object)DBNull.Value : ssnInput);
                command.Parameters.AddWithValue("@fname", string.IsNullOrWhiteSpace(fNameInput) ? (object)DBNull.Value : fNameInput);
                command.Parameters.AddWithValue("@lname", string.IsNullOrWhiteSpace(lNameInput) ? (object)DBNull.Value : lNameInput);

                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    // Fill your text boxes
                    PempIDBox.Text = reader["employeeid"].ToString();
                    PempFNameBox.Text = reader["fname"].ToString();
                    PempLNameBox.Text = reader["lname"].ToString();
                    PempSSNBox.Text = reader["empssn"].ToString();
                    PempPIDBox.Text = reader["positionid"].ToString();
                    PempQIDBox.Text = reader["qualid"].ToString();
                    PempDIDBox.Text = reader["deptid"].ToString();

                    // Handle the DateTimePicker safely
                    if (reader["hiredate"] != DBNull.Value)
                        PempHDateBox.Value = Convert.ToDateTime(reader["hiredate"]);

                    MessageBox.Show($"Employee ID {PempIDBox.Text} found successfully!",
                                    "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("No matching employee found.",
                                    "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

                reader.Close();
            }
        }



        private void PempMonthComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
