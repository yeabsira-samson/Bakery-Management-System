namespace Sara_s_Short_Cake
{
    partial class Order_Detail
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Order_Detail));
            pnlCustomer = new Panel();
            lblknow = new Label();
            btnReturncust = new Button();
            btnnew = new Button();
            pnlCustomer.SuspendLayout();
            SuspendLayout();
            // 
            // pnlCustomer
            // 
            pnlCustomer.BackColor = Color.MistyRose;
            pnlCustomer.Controls.Add(lblknow);
            pnlCustomer.Controls.Add(btnReturncust);
            pnlCustomer.Controls.Add(btnnew);
            pnlCustomer.Location = new Point(141, 116);
            pnlCustomer.Name = "pnlCustomer";
            pnlCustomer.Size = new Size(622, 228);
            pnlCustomer.TabIndex = 0;
            // 
            // lblknow
            // 
            lblknow.AutoSize = true;
            lblknow.Font = new Font("Segoe UI", 16F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblknow.Location = new Point(108, 19);
            lblknow.Name = "lblknow";
            lblknow.Size = new Size(419, 90);
            lblknow.TabIndex = 2;
            lblknow.Text = "Are you new or returning ?\r\n\r\n";
            // 
            // btnReturncust
            // 
            btnReturncust.BackColor = Color.MistyRose;
            btnReturncust.Location = new Point(352, 143);
            btnReturncust.Name = "btnReturncust";
            btnReturncust.Size = new Size(221, 34);
            btnReturncust.TabIndex = 1;
            btnReturncust.Text = "Returning Customer";
            btnReturncust.UseVisualStyleBackColor = false;
            btnReturncust.Click += button2_Click;
            // 
            // btnnew
            // 
            btnnew.BackColor = Color.MistyRose;
            btnnew.Location = new Point(36, 143);
            btnnew.Name = "btnnew";
            btnnew.Size = new Size(221, 34);
            btnnew.TabIndex = 0;
            btnnew.Text = "New Customer";
            btnnew.UseVisualStyleBackColor = false;
            btnnew.Click += btnnew_Click;
            // 
            // Order_Detail
            // 
            AutoScaleDimensions = new SizeF(11F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(880, 450);
            Controls.Add(pnlCustomer);
            Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            MaximizeBox = false;
            Name = "Order_Detail";
            Text = "Order Detail";
            pnlCustomer.ResumeLayout(false);
            pnlCustomer.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlCustomer;
        private Label lblknow;
        private Button btnReturncust;
        private Button btnnew;
    }
}