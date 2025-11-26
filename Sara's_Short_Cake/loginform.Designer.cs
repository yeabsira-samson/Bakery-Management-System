namespace Sara_s_Short_Cake
{
    partial class loginform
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
            lblwelcome = new Label();
            btnlogin = new Button();
            lblpassword = new Label();
            tblpassword = new TextBox();
            SuspendLayout();
            // 
            // lblwelcome
            // 
            lblwelcome.AutoSize = true;
            lblwelcome.Font = new Font("Times New Roman", 22F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblwelcome.Location = new Point(53, 55);
            lblwelcome.Name = "lblwelcome";
            lblwelcome.Size = new Size(617, 102);
            lblwelcome.TabIndex = 1;
            lblwelcome.Text = "Welcome To Sarah's Short Cake \r\n     ";
            // 
            // btnlogin
            // 
            btnlogin.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnlogin.Location = new Point(274, 307);
            btnlogin.Name = "btnlogin";
            btnlogin.Size = new Size(112, 34);
            btnlogin.TabIndex = 2;
            btnlogin.Text = " Login";
            btnlogin.UseVisualStyleBackColor = true;
            btnlogin.Click += btnlogin_Click;
            // 
            // lblpassword
            // 
            lblpassword.AutoSize = true;
            lblpassword.Font = new Font("Times New Roman", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblpassword.Location = new Point(145, 184);
            lblpassword.Name = "lblpassword";
            lblpassword.Size = new Size(103, 25);
            lblpassword.TabIndex = 3;
            lblpassword.Text = "Password";
            // 
            // tblpassword
            // 
            tblpassword.Location = new Point(338, 187);
            tblpassword.Name = "tblpassword";
            tblpassword.Size = new Size(150, 31);
            tblpassword.TabIndex = 4;
            // 
            // loginform
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.MistyRose;
            ClientSize = new Size(800, 450);
            Controls.Add(tblpassword);
            Controls.Add(lblpassword);
            Controls.Add(btnlogin);
            Controls.Add(lblwelcome);
            MaximizeBox = false;
            Name = "loginform";
            Text = "Login Form";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblwelcome;
        private Button btnlogin;
        internal Label lblpassword;
        private TextBox tblpassword;
    }
}