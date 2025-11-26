namespace Sara_s_Short_Cake
{
    partial class Order_check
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Order_check));
            pnlCheck = new Panel();
            btndisplay = new Button();
            btnBack = new Button();
            orderView = new DataGridView();
            pnlCheck.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)orderView).BeginInit();
            SuspendLayout();
            // 
            // pnlCheck
            // 
            pnlCheck.Controls.Add(btndisplay);
            pnlCheck.Controls.Add(btnBack);
            pnlCheck.Controls.Add(orderView);
            pnlCheck.Location = new Point(47, 48);
            pnlCheck.Name = "pnlCheck";
            pnlCheck.Size = new Size(727, 300);
            pnlCheck.TabIndex = 0;
            // 
            // btndisplay
            // 
            btndisplay.BackColor = Color.MistyRose;
            btndisplay.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btndisplay.Location = new Point(597, 263);
            btndisplay.Name = "btndisplay";
            btndisplay.Size = new Size(112, 34);
            btndisplay.TabIndex = 2;
            btndisplay.Text = "Display";
            btndisplay.UseVisualStyleBackColor = false;
            btndisplay.Click += btndisplay_Click;
            // 
            // btnBack
            // 
            btnBack.BackColor = Color.MistyRose;
            btnBack.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnBack.Location = new Point(3, 263);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(112, 34);
            btnBack.TabIndex = 1;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = false;
            btnBack.Click += btnBack_Click;
            // 
            // orderView
            // 
            orderView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            orderView.Location = new Point(3, 3);
            orderView.Name = "orderView";
            orderView.RowHeadersWidth = 62;
            orderView.Size = new Size(724, 225);
            orderView.TabIndex = 0;
            // 
            // Order_check
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(800, 450);
            Controls.Add(pnlCheck);
            MaximizeBox = false;
            Name = "Order_check";
            Text = "Order_check";
            pnlCheck.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)orderView).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlCheck;
        private Button btnBack;
        private DataGridView orderView;
        private Button btndisplay;
    }
}