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
    public partial class Order_Detail : Form
    {
        static string connectionString = "Server=YABU;Database=ID_Replacement;" +
                                      "Trusted_Connection=True; TrustServerCertificate=True;";
        public Order_Detail()
        {
            InitializeComponent();
            pnlCustomer.BackColor = Color.Transparent;
         
        }

        private void btnnew_Click(object sender, EventArgs e)
        {
           
            NewCustomer newCustomer = new NewCustomer();
            newCustomer.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            ReturningCustomer newCustomer = new ReturningCustomer();
            newCustomer.Show();
            this.Hide();
        }
    }
}
