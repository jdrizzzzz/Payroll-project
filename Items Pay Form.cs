using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lab4Payroll
{
    public partial class Items_Pay_Form : Form
    {
        StreamWriter ItemPWriter;
        StreamReader ItemPReader;
        public Items_Pay_Form()
        {
            InitializeComponent();
        }

        private void addItemPayButton_Click(object sender, EventArgs e)
        {
            // Validate inputs
            if (string.IsNullOrWhiteSpace(ItemPayNoBox.Text) ||
                string.IsNullOrWhiteSpace(ItemPayTitleBox.Text) ||
                string.IsNullOrWhiteSpace(ItemPayRateBox.Text))
            {
                MessageBox.Show("Please fill in all ItemPay fields before adding.",
                                "Missing Info", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(ItemPayNoBox.Text, out int itemPayNo))
            {
                MessageBox.Show("ItemPay_No must be a number.",
                                "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(ItemPayRateBox.Text, out decimal itemPayRate))
            {
                MessageBox.Show("ItemPay_Rate must be a valid number.",
                                "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string connectionString = "Data Source=JDRIZ;Initial Catalog=employee;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=True;Application Intent=ReadWrite;Multi Subnet Failover=False";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                string sql = "INSERT INTO ItemPay (ItemPay_No, ItemPay_Title, ItemPay_Rate) VALUES (@ParamNo, @ParamTitle, @ParamRate)";
                SqlCommand command = new SqlCommand(sql, connection);

                command.Parameters.AddWithValue("ParamNo", itemPayNo);
                command.Parameters.AddWithValue("ParamTitle", ItemPayTitleBox.Text.Trim());
                command.Parameters.AddWithValue("ParamRate", itemPayRate);

                command.ExecuteNonQuery();
                connection.Close();

                MessageBox.Show($"ItemPay No {ItemPayNoBox.Text} inserted successfully!",
                                "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }


        private void searchItemPayButton_Click(object sender, EventArgs e)
        {
            string connectionString = "Data Source=JDRIZ;Initial Catalog=employee;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=True;Application Intent=ReadWrite;Multi Subnet Failover=False";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                string sql = "";
                SqlCommand command = new SqlCommand();
                command.Connection = connection;

                // Search by ID first, then by Title
                if (!string.IsNullOrWhiteSpace(ItemPayNoBox.Text))
                {
                    sql = "SELECT * FROM ItemPay WHERE ItemPay_No = @p";
                    command.Parameters.AddWithValue("@p", int.Parse(ItemPayNoBox.Text));
                }
                else if (!string.IsNullOrWhiteSpace(ItemPayTitleBox.Text))
                {
                    sql = "SELECT * FROM ItemPay WHERE ItemPay_Title = @p";
                    command.Parameters.AddWithValue("@p", ItemPayTitleBox.Text.Trim());
                }
                else
                {
                    MessageBox.Show("Please enter a Position ID or Title to search.",
                                    "Input Needed", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                command.CommandText = sql;
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    ItemPayNoBox.Text = reader["ItemPay_No"].ToString();
                    ItemPayTitleBox.Text = reader["ItemPay_Title"].ToString();
                    ItemPayRateBox.Text = reader["ItemPay_Rate"].ToString();

                    MessageBox.Show($"ItemPay No {ItemPayNoBox.Text} found successfully!",
                                    "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("ItemPay record not found.",
                                    "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

                reader.Close();
            }
        }

        private void delItemPayButton_Click(object sender, EventArgs e)
        {
            // Make sure ItemPay_No is filled
            if (string.IsNullOrWhiteSpace(ItemPayNoBox.Text))
            {
                MessageBox.Show("Please enter an ItemPay number before deleting.",
                                "Missing Info", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(ItemPayNoBox.Text, out int itemPayNo))
            {
                MessageBox.Show("ItemPay_No must be a number.",
                                "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string connectionString = "Data Source=JDRIZ;Initial Catalog=employee;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=True;Application Intent=ReadWrite;Multi Subnet Failover=False";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                string sql = "DELETE FROM ItemPay WHERE ItemPay_No = @ParamNo";
                SqlCommand command = new SqlCommand(sql, connection);
                command.Parameters.AddWithValue("ParamNo", itemPayNo);

                int rows = command.ExecuteNonQuery();
                connection.Close();

                if (rows > 0)
                {
                    MessageBox.Show($"ItemPay No {itemPayNo} deleted successfully!",
                                    "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show($"ItemPay No {itemPayNo} not found.",
                                    "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void upItemPayButton_Click(object sender, EventArgs e)
        {
            // Validate inputs
            if (string.IsNullOrWhiteSpace(ItemPayNoBox.Text) ||
                string.IsNullOrWhiteSpace(ItemPayTitleBox.Text) ||
                string.IsNullOrWhiteSpace(ItemPayRateBox.Text))
            {
                MessageBox.Show("Please fill in all ItemPay fields before updating.",
                                "Missing Info", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(ItemPayNoBox.Text, out int itemPayNo))
            {
                MessageBox.Show("ItemPay_No must be a number.",
                                "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!double.TryParse(ItemPayRateBox.Text, out double itemPayRate))
            {
                MessageBox.Show("ItemPay_Rate must be a valid number.",
                                "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string connectionString = "Data Source=JDRIZ;Initial Catalog=employee;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=True;Application Intent=ReadWrite;Multi Subnet Failover=False";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                string sql = "UPDATE ItemPay SET ItemPay_Title=@ParamTitle, ItemPay_Rate=@ParamRate WHERE ItemPay_No=@ParamNo";
                SqlCommand command = new SqlCommand(sql, connection);
                command.Parameters.AddWithValue("ParamNo", itemPayNo);
                command.Parameters.AddWithValue("ParamTitle", ItemPayTitleBox.Text.Trim());
                command.Parameters.AddWithValue("ParamRate", itemPayRate);

                int rows = command.ExecuteNonQuery();
                connection.Close();

                if (rows > 0)
                {
                    MessageBox.Show($"ItemPay No {itemPayNo} updated successfully!",
                                    "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show($"ItemPay No {itemPayNo} not found.",
                                    "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

    }
}
