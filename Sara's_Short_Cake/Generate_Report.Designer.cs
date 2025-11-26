namespace Sara_s_Short_Cake
{
    partial class Generate_Report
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Generate_Report));
            pnlReport = new Panel();
            btnback = new Button();
            btnDelivery = new Button();
            btnDaily = new Button();
            lblReport = new Label();
            pnlReport.SuspendLayout();
            SuspendLayout();
            // 
            // pnlReport
            // 
            pnlReport.Controls.Add(btnback);
            pnlReport.Controls.Add(btnDelivery);
            pnlReport.Controls.Add(btnDaily);
            pnlReport.Controls.Add(lblReport);
            pnlReport.Location = new Point(73, 108);
            pnlReport.Name = "pnlReport";
            pnlReport.Size = new Size(607, 226);
            pnlReport.TabIndex = 0;
            // 
            // btnback
            // 
            btnback.BackColor = Color.MistyRose;
            btnback.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnback.Location = new Point(464, 153);
            btnback.Name = "btnback";
            btnback.Size = new Size(112, 34);
            btnback.TabIndex = 3;
            btnback.Text = "Back";
            btnback.UseVisualStyleBackColor = false;
            btnback.Click += btnback_Click;
            // 
            // btnDelivery
            // 
            btnDelivery.BackColor = Color.MistyRose;
            btnDelivery.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDelivery.Location = new Point(227, 153);
            btnDelivery.Name = "btnDelivery";
            btnDelivery.Size = new Size(112, 34);
            btnDelivery.TabIndex = 2;
            btnDelivery.Text = "Delivery";
            btnDelivery.UseVisualStyleBackColor = false;
            btnDelivery.Click += btnDelivery_Click;
            // 
            // btnDaily
            // 
            btnDaily.BackColor = Color.MistyRose;
            btnDaily.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDaily.Location = new Point(26, 153);
            btnDaily.Name = "btnDaily";
            btnDaily.Size = new Size(112, 34);
            btnDaily.TabIndex = 1;
            btnDaily.Text = "Daily";
            btnDaily.UseVisualStyleBackColor = false;
            btnDaily.Click += btnDaily_Click;
            // 
            // lblReport
            // 
            lblReport.AutoSize = true;
            lblReport.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblReport.Location = new Point(26, 31);
            lblReport.Name = "lblReport";
            lblReport.Size = new Size(549, 64);
            lblReport.TabIndex = 0;
            lblReport.Text = "What type of report do you want to generate ?\r\n\r\n";
            // 
            // Generate_Report
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(800, 450);
            Controls.Add(pnlReport);
            MaximizeBox = false;
            Name = "Generate_Report";
            Text = "Generate Report";
            pnlReport.ResumeLayout(false);
            pnlReport.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlReport;
        private Button btnDelivery;
        private Button btnDaily;
        private Label lblReport;
        private Button btnback;
    }
}