namespace Sara_s_Short_Cake
{
    partial class Addingredient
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Addingredient));
            lblname = new Label();
            lblquantity = new Label();
            tblname = new TextBox();
            tblquantity = new TextBox();
            lblphonenumber = new Label();
            tblphonenumber = new TextBox();
            btnBack = new Button();
            btnAdd = new Button();
            SuspendLayout();
            // 
            // lblname
            // 
            lblname.AutoSize = true;
            lblname.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblname.Location = new Point(110, 62);
            lblname.Name = "lblname";
            lblname.Size = new Size(68, 28);
            lblname.TabIndex = 0;
            lblname.Text = "Name";
            // 
            // lblquantity
            // 
            lblquantity.AutoSize = true;
            lblquantity.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblquantity.Location = new Point(77, 168);
            lblquantity.Name = "lblquantity";
            lblquantity.Size = new Size(101, 28);
            lblquantity.TabIndex = 2;
            lblquantity.Text = "Quantity ";
            // 
            // tblname
            // 
            tblname.Location = new Point(247, 61);
            tblname.Name = "tblname";
            tblname.Size = new Size(150, 31);
            tblname.TabIndex = 3;
            // 
            // tblquantity
            // 
            tblquantity.Location = new Point(247, 135);
            tblquantity.Name = "tblquantity";
            tblquantity.Size = new Size(150, 31);
            tblquantity.TabIndex = 5;
            // 
            // lblphonenumber
            // 
            lblphonenumber.AutoSize = true;
            lblphonenumber.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblphonenumber.Location = new Point(54, 259);
            lblphonenumber.Name = "lblphonenumber";
            lblphonenumber.Size = new Size(156, 56);
            lblphonenumber.TabIndex = 6;
            lblphonenumber.Text = "Supplier \r\nPhone number ";
            // 
            // tblphonenumber
            // 
            tblphonenumber.Location = new Point(247, 274);
            tblphonenumber.Name = "tblphonenumber";
            tblphonenumber.Size = new Size(150, 31);
            tblphonenumber.TabIndex = 7;
            // 
            // btnBack
            // 
            btnBack.BackColor = Color.MistyRose;
            btnBack.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnBack.Location = new Point(0, 404);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(112, 34);
            btnBack.TabIndex = 8;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = false;
            btnBack.Click += btnBack_Click;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.MistyRose;
            btnAdd.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAdd.Location = new Point(676, 404);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(112, 34);
            btnAdd.TabIndex = 9;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // Addingredient
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(800, 450);
            Controls.Add(btnAdd);
            Controls.Add(btnBack);
            Controls.Add(tblphonenumber);
            Controls.Add(lblphonenumber);
            Controls.Add(tblquantity);
            Controls.Add(tblname);
            Controls.Add(lblquantity);
            Controls.Add(lblname);
            MaximizeBox = false;
            Name = "Addingredient";
            Text = "Add ingredient";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblname;
        private Label lblquantity;
        private TextBox tblname;
        private TextBox tblquantity;
        private Label lblphonenumber;
        private TextBox tblphonenumber;
        private Button btnBack;
        private Button btnAdd;
    }
}