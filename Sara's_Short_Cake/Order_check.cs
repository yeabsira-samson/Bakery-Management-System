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
    public partial class Order_check : Form
    {
        static string connectionString = "Server=YABU;Database=Sarah_short_cake;" +
                                      "Trusted_Connection=True; TrustServerCertificate=True;";
        public Order_check()
        {

            InitializeComponent();
            pnlCheck.BackColor = Color.Transparent;
            //this.Load += new System.EventHandler(this.Form1_Load);


        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            //back
            Form1 form = new Form1();
            form.Show();
            this.Hide();
        }
        
        public void gridView2()
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    using (SqlDataAdapter adapter = new SqlDataAdapter("Order_Check", connection))
                    {
                        adapter.SelectCommand.CommandType = CommandType.StoredProcedure;

                        DataTable dataTable = new DataTable();
                        adapter.Fill(dataTable);

                        if (dataTable.Rows.Count == 0)
                        {
                            MessageBox.Show("No records found.");
                        }

                        
                        orderView.DataSource = dataTable;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error: {ex.Message}");
                }
            }
        }

        private void btndisplay_Click(object sender, EventArgs e)
        {
            gridView2();
        }
    }
}

