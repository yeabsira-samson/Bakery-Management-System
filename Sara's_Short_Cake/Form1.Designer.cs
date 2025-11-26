namespace Sara_s_Short_Cake
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblwelcome = new Label();
            btnaddOrder = new Button();
            btncheckOrder = new Button();
            btncheckIngrident = new Button();
            btngenerateReport = new Button();
            btnback = new Button();
            lblname = new Label();
            SuspendLayout();
            // 
            // lblwelcome
            // 
            lblwelcome.AutoSize = true;
            lblwelcome.Font = new Font("Times New Roman", 24F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblwelcome.Location = new Point(300, 33);
            lblwelcome.Name = "lblwelcome";
            lblwelcome.Size = new Size(442, 54);
            lblwelcome.TabIndex = 0;
            lblwelcome.Text = "How can i help you ?\r\n";
            // 
            // btnaddOrder
            // 
            btnaddOrder.BackColor = Color.Snow;
            btnaddOrder.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            btnaddOrder.Location = new Point(300, 164);
            btnaddOrder.Name = "btnaddOrder";
            btnaddOrder.Size = new Size(201, 34);
            btnaddOrder.TabIndex = 1;
            btnaddOrder.Text = "Add Order";
            btnaddOrder.UseVisualStyleBackColor = false;
            btnaddOrder.Click += btnaddOrder_Click;
            // 
            // btncheckOrder
            // 
            btncheckOrder.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            btncheckOrder.Location = new Point(589, 164);
            btncheckOrder.Name = "btncheckOrder";
            btncheckOrder.Size = new Size(210, 34);
            btncheckOrder.TabIndex = 2;
            btncheckOrder.Text = "Check Order";
            btncheckOrder.UseVisualStyleBackColor = true;
            btncheckOrder.Click += btncheckOrder_Click;
            // 
            // btncheckIngrident
            // 
            btncheckIngrident.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            btncheckIngrident.Location = new Point(589, 246);
            btncheckIngrident.Name = "btncheckIngrident";
            btncheckIngrident.Size = new Size(247, 44);
            btncheckIngrident.TabIndex = 3;
            btncheckIngrident.Text = "Check Ingredients\r\n";
            btncheckIngrident.UseVisualStyleBackColor = true;
            btncheckIngrident.Click += btncheckIngrident_Click;
            // 
            // btngenerateReport
            // 
            btngenerateReport.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            btngenerateReport.Location = new Point(270, 251);
            btngenerateReport.Name = "btngenerateReport";
            btngenerateReport.Size = new Size(247, 34);
            btngenerateReport.TabIndex = 4;
            btngenerateReport.Text = "Generate Report ";
            btngenerateReport.UseVisualStyleBackColor = true;
            btngenerateReport.Click += btngenerateReport_Click;
            // 
            // btnback
            // 
            btnback.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            btnback.Location = new Point(407, 335);
            btnback.Name = "btnback";
            btnback.Size = new Size(247, 34);
            btnback.TabIndex = 5;
            btnback.Text = "Back ";
            btnback.UseVisualStyleBackColor = true;
            btnback.Click += btnback_Click;
            // 
            // lblname
            // 
            lblname.AutoSize = true;
            lblname.Font = new Font("Times New Roman", 16F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblname.Location = new Point(486, 107);
            lblname.Name = "lblname";
            lblname.Size = new Size(110, 36);
            lblname.TabIndex = 6;
            lblname.Text = "Owner ";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.MistyRose;
            ClientSize = new Size(1040, 576);
            Controls.Add(lblname);
            Controls.Add(btnback);
            Controls.Add(btngenerateReport);
            Controls.Add(btncheckIngrident);
            Controls.Add(btncheckOrder);
            Controls.Add(btnaddOrder);
            Controls.Add(lblwelcome);
            Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Margin = new Padding(4);
            MaximizeBox = false;
            Name = "Form1";
            Text = "Sara's Short Cake";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblwelcome;
        internal Button btnaddOrder;
        internal Button btncheckOrder;
        internal Button btncheckIngrident;
        internal Button btngenerateReport;
        internal Button btnback;
        internal Label lblname;
    }
}
