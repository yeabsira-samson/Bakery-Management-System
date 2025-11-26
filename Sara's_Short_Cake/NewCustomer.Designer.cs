namespace Sara_s_Short_Cake
{
    partial class NewCustomer
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(NewCustomer));
            panlAddnewCustomer = new Panel();
            btnOrder = new Button();
            tblEmail = new TextBox();
            tblPhoneNumber = new TextBox();
            tblLastName = new TextBox();
            tblFirstName = new TextBox();
            btnSubmit = new Button();
            lblEmail = new Label();
            lblPhoneNumber = new Label();
            lblLastName = new Label();
            lblFirstName = new Label();
            panlAddnewCustomer.SuspendLayout();
            SuspendLayout();
            // 
            // panlAddnewCustomer
            // 
            panlAddnewCustomer.Controls.Add(btnOrder);
            panlAddnewCustomer.Controls.Add(tblEmail);
            panlAddnewCustomer.Controls.Add(tblPhoneNumber);
            panlAddnewCustomer.Controls.Add(tblLastName);
            panlAddnewCustomer.Controls.Add(tblFirstName);
            panlAddnewCustomer.Controls.Add(btnSubmit);
            panlAddnewCustomer.Controls.Add(lblEmail);
            panlAddnewCustomer.Controls.Add(lblPhoneNumber);
            panlAddnewCustomer.Controls.Add(lblLastName);
            panlAddnewCustomer.Controls.Add(lblFirstName);
            panlAddnewCustomer.Location = new Point(95, 84);
            panlAddnewCustomer.Name = "panlAddnewCustomer";
            panlAddnewCustomer.Size = new Size(646, 354);
            panlAddnewCustomer.TabIndex = 0;
            // 
            // btnOrder
            // 
            btnOrder.BackColor = Color.MistyRose;
            btnOrder.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnOrder.Location = new Point(459, 307);
            btnOrder.Name = "btnOrder";
            btnOrder.Size = new Size(112, 34);
            btnOrder.TabIndex = 9;
            btnOrder.Text = "Order";
            btnOrder.UseVisualStyleBackColor = false;
            btnOrder.Click += btnOrder_Click;
            // 
            // tblEmail
            // 
            tblEmail.Location = new Point(262, 237);
            tblEmail.Name = "tblEmail";
            tblEmail.Size = new Size(150, 31);
            tblEmail.TabIndex = 8;
            // 
            // tblPhoneNumber
            // 
            tblPhoneNumber.Location = new Point(262, 171);
            tblPhoneNumber.Name = "tblPhoneNumber";
            tblPhoneNumber.Size = new Size(150, 31);
            tblPhoneNumber.TabIndex = 7;
            // 
            // tblLastName
            // 
            tblLastName.Location = new Point(262, 102);
            tblLastName.Name = "tblLastName";
            tblLastName.Size = new Size(150, 31);
            tblLastName.TabIndex = 6;
            // 
            // tblFirstName
            // 
            tblFirstName.Location = new Point(262, 36);
            tblFirstName.Name = "tblFirstName";
            tblFirstName.Size = new Size(150, 31);
            tblFirstName.TabIndex = 5;
            // 
            // btnSubmit
            // 
            btnSubmit.BackColor = Color.MistyRose;
            btnSubmit.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSubmit.Location = new Point(88, 307);
            btnSubmit.Name = "btnSubmit";
            btnSubmit.Size = new Size(112, 34);
            btnSubmit.TabIndex = 4;
            btnSubmit.Text = "Submit";
            btnSubmit.UseVisualStyleBackColor = false;
            btnSubmit.Click += btnSubmit_Click;
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblEmail.Location = new Point(88, 237);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(58, 25);
            lblEmail.TabIndex = 3;
            lblEmail.Text = "Email";
            // 
            // lblPhoneNumber
            // 
            lblPhoneNumber.AutoSize = true;
            lblPhoneNumber.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPhoneNumber.Location = new Point(86, 171);
            lblPhoneNumber.Name = "lblPhoneNumber";
            lblPhoneNumber.Size = new Size(140, 25);
            lblPhoneNumber.TabIndex = 2;
            lblPhoneNumber.Text = "Phone Number";
            // 
            // lblLastName
            // 
            lblLastName.AutoSize = true;
            lblLastName.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblLastName.Location = new Point(88, 102);
            lblLastName.Name = "lblLastName";
            lblLastName.Size = new Size(101, 25);
            lblLastName.TabIndex = 1;
            lblLastName.Text = "Last Name";
            // 
            // lblFirstName
            // 
            lblFirstName.AutoSize = true;
            lblFirstName.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblFirstName.Location = new Point(86, 36);
            lblFirstName.Name = "lblFirstName";
            lblFirstName.Size = new Size(103, 25);
            lblFirstName.TabIndex = 0;
            lblFirstName.Text = "First Name";
            // 
            // NewCustomer
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(800, 450);
            Controls.Add(panlAddnewCustomer);
            MaximizeBox = false;
            Name = "NewCustomer";
            Text = "New Customer Registration ";
            panlAddnewCustomer.ResumeLayout(false);
            panlAddnewCustomer.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panlAddnewCustomer;
        private TextBox tblFirstName;
        private Button btnSubmit;
        private Label lblEmail;
        private Label lblPhoneNumber;
        private Label lblLastName;
        private Label lblFirstName;
        private TextBox tblEmail;
        private TextBox tblPhoneNumber;
        private TextBox tblLastName;
        private Button btnOrder;
    }
}