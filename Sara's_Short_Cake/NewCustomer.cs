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

namespace Sara_s_Short_Cake
{
    public partial class NewCustomer : Form
    {
        static string connectionString = "Server=YABU;Database=Sarah_short_cake;" +
                                      "Trusted_Connection=True; TrustServerCertificate=True;";
        public NewCustomer()
        {
            InitializeComponent();
            panlAddnewCustomer.BackColor = Color.Transparent;
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            //procedure
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    SqlCommand command = new SqlCommand("Submit", connection);
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@First_Name", tblFirstName.Text);
                    command.Parameters.AddWithValue("@Last_Name", tblLastName.Text);
                    command.Parameters.AddWithValue("@Email", tblEmail.Text);
                    command.Parameters.AddWithValue("@Phone_Number", tblPhoneNumber.Text);

                    connection.Open();
                    int rowsAffected = command.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Data inserted successfully.", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("No rows were inserted.", "Warning",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
               
            }
            catch (SqlException sq)
            {
                MessageBox.Show($"Connection failed: {sq.Message}", "Error", MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
        

        private void btnOrder_Click(object sender, EventArgs e)
        {
            
            ReturningCustomer returningCustomer = new ReturningCustomer();
            returningCustomer.Show();
            this.Hide();
        }
    }
}
