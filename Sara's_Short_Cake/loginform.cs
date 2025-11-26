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
    public partial class loginform : Form
    {
        static string connectionString = "Server=YABU;Database=Sarah_short_cake;" +
                                      "Trusted_Connection=True; TrustServerCertificate=True;";
        public loginform()
        {
            InitializeComponent();
            Form1 form1 = new Form1();
            form1.Hide();
        }

        private void btnlogin_Click(object sender, EventArgs e)
        {
            //login
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {

                    SqlCommand command = new SqlCommand("uspLogin_info ", connection);

                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@password", tblpassword.Text);
                    SqlParameter outputParam = new SqlParameter("@result", SqlDbType.Int)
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
                            form.lblname.Text = " Staff";
                            form.btngenerateReport.SetBounds(407,251,247,34);
                            form.Show();
                            this.Hide();
                            
                        }
                        else
                        {
                            MessageBox.Show("Invalid login credentials!", "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                             this.Show();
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

        
    


     
