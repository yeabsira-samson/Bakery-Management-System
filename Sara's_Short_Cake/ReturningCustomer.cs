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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Sara_s_Short_Cake
{
    public partial class ReturningCustomer : Form
    {
        static string connectionString = "Server=YABU;Database=Sarah_short_cake;" +
                                      "Trusted_Connection=True; TrustServerCertificate=True;";
        public ReturningCustomer()
        {
            InitializeComponent();
            pnlOrderDetail.BackColor = Color.Transparent;
            pnlSalseOrderDetail.BackColor = Color.Transparent;
            pnlSalseOrderDetail.Hide();
            lblAddress.Visible = false;
            tblAddress.Visible = false;
            radioDelivery.CheckedChanged += radioDelivery_CheckedChanged;
            radioPickup.CheckedChanged += radioPickup_CheckedChanged;
            this.Load += new System.EventHandler(this.Form1_Load);

        }

        private void radioDelivery_CheckedChanged(object sender, EventArgs e)
        {
            if (radioDelivery.Checked)
            {
                lblAddress.Visible = true;
                tblAddress.Visible = true;
            }
        }

        private void radioPickup_CheckedChanged(object sender, EventArgs e)
        {
            if (radioPickup.Checked)
            {
                lblAddress.Visible = false;
                tblAddress.Visible = false;
                tblAddress.Text = "";
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            dataGridViewoforderinsert.ColumnCount = 8;
            dataGridViewoforderinsert.Columns[0].Name = "Quantity";
            dataGridViewoforderinsert.Columns[1].Name = "Flavor_of_cake";
            dataGridViewoforderinsert.Columns[2].Name = "Cake_Color";
            dataGridViewoforderinsert.Columns[3].Name = "Icing_color";
            dataGridViewoforderinsert.Columns[4].Name = "Flavor_of_icing";
            dataGridViewoforderinsert.Columns[5].Name = "Decoration";
            dataGridViewoforderinsert.Columns[6].Name = "unit_price";
            dataGridViewoforderinsert.Columns[7].Name = "Total price";


        }




        private void btnSearch_Click(object sender, EventArgs e)
        {
            // search and display in the textbox 
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    SqlCommand command = new SqlCommand("Search", connection);
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@phone_number", tblSearch.Text);

                    SqlParameter outputParam = new SqlParameter("@id", SqlDbType.Int)
                    {
                        Direction = ParameterDirection.Output
                    };
                    command.Parameters.Add(outputParam);

                    connection.Open();
                    command.ExecuteNonQuery();

                    tblSearch.Text = outputParam.Value.ToString();
                }
            }
            catch (SqlException sq)
            {
                MessageBox.Show($"Connection failed: {sq.Message}", "Error", MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }



        private void btnNext_Click(object sender, EventArgs e)
        {
            //move to the next Panel
            pnlSalseOrderDetail.Show();
            lblAddress.Visible = false;
            tblAddress.Visible = false;
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            //go back
            pnlSalseOrderDetail.Hide();
            pnlOrderDetail.Show();
        }

       
  private void btnSubmit2_Click(object sender, EventArgs e)
        {
            //submit the form to sales order detail and order 
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    SqlCommand orderCmd = new SqlCommand("usp_InsertOrder", conn);
                    orderCmd.CommandType = CommandType.StoredProcedure;

                    orderCmd.Parameters.AddWithValue("@Customer_Id", Convert.ToInt32(tblId.Text));
                    orderCmd.Parameters.AddWithValue("@Order_Date", dateTimePickerOforder.Value.Date);
                    DateTime date;

                    if (!DateTime.TryParse(dateTimePickerOforder.Text, out date) || date < DateTime.Today)
                    {
                        MessageBox.Show("Invalid date. Please select a valid future date.",
                            "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    if (!DateTime.TryParse(dateTimePickerOfPickup.Text, out date) || date < DateTime.Today)
                    {
                        MessageBox.Show("Invalid date. Please select a valid future date.",
                            "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    orderCmd.Parameters.AddWithValue("@PickUp_date", dateTimePickerOfPickup.Value.Date);

                    if (radioDelivery.Checked)
                    {
                        orderCmd.Parameters.AddWithValue("@PickUp_Option", radioDelivery.Text);
                        orderCmd.Parameters.AddWithValue("@Delivery_Address", tblAddress.Text);
                    }
                    else
                    {
                        orderCmd.Parameters.AddWithValue("@PickUp_Option", radioPickup.Text);
                        orderCmd.Parameters.AddWithValue("@Delivery_Address", DBNull.Value);
                    }

                    SqlParameter orderIdParam = new SqlParameter("@Order_Id", SqlDbType.Int)
                    {
                        Direction = ParameterDirection.Output
                    };
                    orderCmd.Parameters.Add(orderIdParam);

                    orderCmd.ExecuteNonQuery();
                    int orderId = (int)orderIdParam.Value;

                    // 2. Loop through DataGridView and insert each sales order detail row
                    foreach (DataGridViewRow row in dataGridViewoforderinsert.Rows)
                    {
                        if (row.IsNewRow) continue; // skip empty row

                        SqlCommand detailCmd = new SqlCommand("usp_InsertSalesOrderDetail", conn);
                        detailCmd.CommandType = CommandType.StoredProcedure;

                        detailCmd.Parameters.AddWithValue("@Flavor_of_cake",
                            row.Cells["Flavor_of_cake"].Value?.ToString());
                        detailCmd.Parameters.AddWithValue("@Cake_Color",
                            row.Cells["Cake_color"].Value?.ToString());
                        detailCmd.Parameters.AddWithValue("@Flavor_of_icing",
                            row.Cells["Flavor_of_icing"].Value?.ToString());
                        detailCmd.Parameters.AddWithValue("@Icing_color",
                            row.Cells["Icing_color"].Value?.ToString());
                        detailCmd.Parameters.AddWithValue("@Decoration",
                            row.Cells["Decoration"].Value?.ToString());
                        detailCmd.Parameters.AddWithValue("@Quantity",
                            Convert.ToInt32(row.Cells["Quantity"].Value));
                        detailCmd.Parameters.AddWithValue("@unit_price",
                            Convert.ToDecimal(row.Cells["unit_price"].Value));
                        detailCmd.Parameters.AddWithValue("@order_id", orderId);

                        detailCmd.ExecuteNonQuery();
                    }

                    // Fetch the total price after all details are inserted
                    SqlCommand totalPriceCmd = new SqlCommand("GetCustomerTotalPrice", conn);
                    totalPriceCmd.CommandType = CommandType.StoredProcedure;

                    totalPriceCmd.Parameters.AddWithValue("@customer_id", Convert.ToInt32(tblId.Text));

                    SqlParameter totalPriceParam = new SqlParameter("@total", SqlDbType.Money)
                    {
                        Direction = ParameterDirection.Output
                    };
                    totalPriceCmd.Parameters.Add(totalPriceParam);

                    totalPriceCmd.ExecuteNonQuery();

                    decimal totalPrice = (decimal)totalPriceParam.Value;

                    foreach (DataGridViewRow row in dataGridViewoforderinsert.Rows)
                    {
                        if (row.IsNewRow) continue;
                        row.Cells["Total Price"].Value = "ETB " + totalPrice.ToString("N2"); 
                    }

                    MessageBox.Show("Order and details submitted successfully!", "Success",
                        MessageBoxButtons.OKCancel, MessageBoxIcon.Information);

                    Form1 form1 = new Form1();
                    form1.Show();
                    this.Hide();
                }
            }

            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

            
        

        private void btnCancle_Click(object sender, EventArgs e)
        {
            string input = Microsoft.VisualBasic.Interaction.InputBox(
                "Enter the Customer ID to cancel the order:",
                "Cancel Order",
                "");

            if (!string.IsNullOrEmpty(input))
            {
                if (int.TryParse(input, out int customerId))
                {
                    try
                    {
                        var result = MessageBox.Show(
                            $"Are you sure you want to cancel the order for Customer ID: {customerId}?",
                            "Confirmation",
                            MessageBoxButtons.OKCancel,
                            MessageBoxIcon.Question);

                        if (result == DialogResult.OK)
                        {
                            using (SqlConnection con = new SqlConnection(connectionString))
                            {
                                con.Open();
                                using (SqlCommand cmd = new SqlCommand("Cancle", con)) // or "Cancel" if that's the correct name
                                {
                                    cmd.CommandType = CommandType.StoredProcedure;
                                    cmd.Parameters.AddWithValue("@id", customerId);

                                    int row = cmd.ExecuteNonQuery();

                                    if (row > 0)
                                    {
                                        MessageBox.Show("The Order has been cancelled successfully.",
                                            "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                    }
                                    else
                                    {
                                        MessageBox.Show("ID not found.",
                                            "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                    }
                                }
                            }
                        }
                    }
                    catch (SqlException ex)
                    {
                        MessageBox.Show($"A database error occurred: {ex.Message}",
                            "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"An error occurred: {ex.Message}",
                            "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    MessageBox.Show("Please enter a valid numeric Customer ID.",
                        "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            else
            {
                MessageBox.Show("Operation cancelled. No Customer ID provided.",
                    "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}