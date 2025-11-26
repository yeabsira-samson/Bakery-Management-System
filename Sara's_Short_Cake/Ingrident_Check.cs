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
    public partial class Ingrident_Check : Form
    {
        static string connectionString = "Server=YABU;Database=Sarah_short_cake;" +
                                      "Trusted_Connection=True; TrustServerCertificate=True;";
        public Ingrident_Check()
        {
            InitializeComponent();

        }

        public void gridView2()
        {

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    //fetch data from the database
                    using (SqlDataAdapter adapter = new SqlDataAdapter("Ingrident_Check", connection))
                    {

                        adapter.SelectCommand.CommandType = CommandType.StoredProcedure;

                        DataTable dataTable = new DataTable();
                        //fills the retrieved data
                        adapter.Fill(dataTable);

                        // Bind the DataTable to the DataGridView
                        ingridentView.DataSource = dataTable;

                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error: {ex.Message}");
                }
            }


        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            //back
            this.Hide();
            Form1 form1 = new Form1();
            form1.btnaddOrder.Visible = false;
            form1.btncheckOrder.Visible = false;
            form1.Show();
        }

        private void btndisplay_Click(object sender, EventArgs e)
        {
            gridView2();
        }

        private void btningred_Click(object sender, EventArgs e)
        {
            // adding 
            Addingredient a = new Addingredient();
            a.Show();
            this.Hide();
        }
    }
}
