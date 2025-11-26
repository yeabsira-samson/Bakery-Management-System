namespace Sara_s_Short_Cake
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();


        }
        private int userRole;

        public Form1(int role)
        {
            InitializeComponent();
            userRole = role;
        }


        private void btnaddOrder_Click(object sender, EventArgs e)
        {
            Order_Detail form2 = new Order_Detail();
            form2.Show();
            this.Hide();


        }

        private void btncheckIngrident_Click(object sender, EventArgs e)
        {
            Ingrident_Check ingrident_Check = new Ingrident_Check();
            ingrident_Check.Show();
            this.Hide();

        }

        private void btncheckOrder_Click(object sender, EventArgs e)
        {

            Order_check order_Check = new Order_check();
            order_Check.Show();
            this.Hide();

        }

        private void btngenerateReport_Click(object sender, EventArgs e)
        {

            Generate_Report generate_Report = new Generate_Report();
            generate_Report.Show();
            this.Hide();
        }

        private void btnback_Click(object sender, EventArgs e)
        {
            //back
            loginform l = new loginform();
            l.Show();
            this.Hide();
        }
    }
}
