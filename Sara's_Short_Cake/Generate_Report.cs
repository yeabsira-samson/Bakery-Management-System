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
using ClosedXML.Excel;


namespace Sara_s_Short_Cake
{
    public partial class Generate_Report : Form
    {
        static string connectionString = "Server=YABU;Database=Sarah_short_cake;" +
                                      "Trusted_Connection=True; TrustServerCertificate=True;";
        public Generate_Report()
        {
            InitializeComponent();
            pnlReport.BackColor = Color.Transparent;
        }
        private int userRole;

        public Generate_Report(int role)
        {
            InitializeComponent();
            userRole = role;
        }
        //Daliy_report
        private void btnDaily_Click(object sender, EventArgs e)
        {
            //daliy

            string timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
            string filePath = $@"C:\Users\25192\OneDrive\Desktop\Daily report_{timestamp}.xlsx";

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    using (SqlCommand command = new SqlCommand("Daliy_report", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            using (var workbook = new XLWorkbook())
                            {
                                var worksheet = workbook.Worksheets.Add("Delivery Report");

                                // Write headers
                                for (int col = 0; col < reader.FieldCount; col++)
                                {
                                    worksheet.Cell(1, col + 1).Value = reader.GetName(col);
                                }

                                // Write data rows
                                int row = 2;
                                while (reader.Read())
                                {
                                    for (int col = 0; col < reader.FieldCount; col++)
                                    {
                                        worksheet.Cell(row, col + 1).Value = reader[col].ToString();

                                    }
                                    row++;
                                }

                                workbook.SaveAs(filePath);
                                MessageBox.Show($"Excel file created successfully at:\n{filePath}",
                                    "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred:\n" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void btnDelivery_Click(object sender, EventArgs e)
        {
            string timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
            string filePath = $@"C:\Users\25192\OneDrive\Desktop\Delivery report_{timestamp}.xlsx";

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    using (SqlCommand command = new SqlCommand("Delivery_Report", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            using (var workbook = new XLWorkbook())
                            {
                                var worksheet = workbook.Worksheets.Add("Delivery Report");

                                // Write headers
                                for (int col = 0; col < reader.FieldCount; col++)
                                {
                                    worksheet.Cell(1, col + 1).Value = reader.GetName(col);
                                }

                                // Write data rows
                                int row = 2;
                                while (reader.Read())
                                {
                                    for (int col = 0; col < reader.FieldCount; col++)
                                    {
                                        worksheet.Cell(row, col + 1).Value = reader[col].ToString();

                                    }
                                    row++;
                                }

                                workbook.SaveAs(filePath);
                                MessageBox.Show($"Excel file created successfully at:\n{filePath}",
                                    "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred:\n" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnback_Click(object sender, EventArgs e)
        {
            //back
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {

                    SqlCommand command = new SqlCommand("hide", connection);

                    command.CommandType = CommandType.StoredProcedure;
                    
                    SqlParameter outputParam = new SqlParameter("@val", SqlDbType.Int)
                    {
                        Direction = ParameterDirection.Output
                    };
                    command.Parameters.Add(outputParam);

                    connection.Open();
                    command.ExecuteNonQuery();
                    int role = (int)outputParam.Value;
                    if (role != null)
                    {
                        this.Hide();
                        if (role == 1)
                        {
                            Form1 form = new Form1();
                            form.btnaddOrder.Visible = false;
                            form.btncheckOrder.Visible = false;
                            form.Show();
                            this.Hide();

                        }
                        else if (role == 2)
                        {
                            Form1 form = new Form1();
                            form.btncheckIngrident.Visible = false;
                            form.Show();
                            this.Hide();
                        }
                    }
                }

            }
            catch (SqlException sq)
            {
                MessageBox.Show($"Connection failed: {sq.Message}", "Error", MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
    }
 

    