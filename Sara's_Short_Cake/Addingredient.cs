using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace Sara_s_Short_Cake
{
    public partial class Addingredient : Form
    {
        static string connectionString = "Server=YABU;Database=Sarah_short_cake;" +
                                     "Trusted_Connection=True; TrustServerCertificate=True;";
        public Addingredient()
        {
            InitializeComponent();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            //back
            Ingrident_Check i = new Ingrident_Check();
            i.Show();
            this.Hide();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            //add
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    SqlCommand command = new SqlCommand("Add_ingredient", connection);
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@name ", tblname.Text);
                    command.Parameters.AddWithValue("@quantity", tblquantity.Text);
                    command.Parameters.AddWithValue("@phone", tblphonenumber.Text);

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
    }
}
