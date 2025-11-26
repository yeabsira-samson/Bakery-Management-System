namespace Sara_s_Short_Cake
{
    partial class ReturningCustomer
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ReturningCustomer));
            lblSearch = new Label();
            tblSearch = new TextBox();
            btnSearch = new Button();
            lblI = new Label();
            tblId = new TextBox();
            lblOrderdate = new Label();
            dateTimePickerOforder = new DateTimePicker();
            lblPickUp = new Label();
            dateTimePickerOfPickup = new DateTimePicker();
            lblOption = new Label();
            btnNext = new Button();
            radioDelivery = new RadioButton();
            radioPickup = new RadioButton();
            lblAddress = new Label();
            tblAddress = new TextBox();
            pnlOrderDetail = new Panel();
            pnlSalseOrderDetail = new Panel();
            btnCancle = new Button();
            btnBack = new Button();
            btnSubmit2 = new Button();
            dataGridViewoforderinsert = new DataGridView();
            pnlOrderDetail.SuspendLayout();
            pnlSalseOrderDetail.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewoforderinsert).BeginInit();
            SuspendLayout();
            // 
            // lblSearch
            // 
            lblSearch.AutoSize = true;
            lblSearch.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSearch.Location = new Point(21, 33);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(74, 25);
            lblSearch.TabIndex = 0;
            lblSearch.Text = "Search ";
            // 
            // tblSearch
            // 
            tblSearch.Location = new Point(138, 27);
            tblSearch.Name = "tblSearch";
            tblSearch.Size = new Size(150, 31);
            tblSearch.TabIndex = 1;
            // 
            // btnSearch
            // 
            btnSearch.BackColor = Color.MistyRose;
            btnSearch.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSearch.Location = new Point(326, 24);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(112, 34);
            btnSearch.TabIndex = 2;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Click += btnSearch_Click;
            // 
            // lblI
            // 
            lblI.AutoSize = true;
            lblI.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblI.Location = new Point(21, 94);
            lblI.Name = "lblI";
            lblI.Size = new Size(115, 25);
            lblI.TabIndex = 3;
            lblI.Text = "Customer Id";
            // 
            // tblId
            // 
            tblId.Location = new Point(154, 91);
            tblId.Name = "tblId";
            tblId.Size = new Size(150, 31);
            tblId.TabIndex = 4;
            // 
            // lblOrderdate
            // 
            lblOrderdate.AutoSize = true;
            lblOrderdate.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblOrderdate.Location = new Point(21, 151);
            lblOrderdate.Name = "lblOrderdate";
            lblOrderdate.Size = new Size(103, 25);
            lblOrderdate.TabIndex = 5;
            lblOrderdate.Text = "order Date";
            // 
            // dateTimePickerOforder
            // 
            dateTimePickerOforder.Location = new Point(138, 151);
            dateTimePickerOforder.Name = "dateTimePickerOforder";
            dateTimePickerOforder.Size = new Size(300, 31);
            dateTimePickerOforder.TabIndex = 6;
            // 
            // lblPickUp
            // 
            lblPickUp.AutoSize = true;
            lblPickUp.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPickUp.Location = new Point(21, 212);
            lblPickUp.Name = "lblPickUp";
            lblPickUp.Size = new Size(119, 25);
            lblPickUp.TabIndex = 7;
            lblPickUp.Text = "Pick up Date";
            // 
            // dateTimePickerOfPickup
            // 
            dateTimePickerOfPickup.Location = new Point(154, 212);
            dateTimePickerOfPickup.Name = "dateTimePickerOfPickup";
            dateTimePickerOfPickup.Size = new Size(300, 31);
            dateTimePickerOfPickup.TabIndex = 8;
            // 
            // lblOption
            // 
            lblOption.AutoSize = true;
            lblOption.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblOption.Location = new Point(21, 291);
            lblOption.Name = "lblOption";
            lblOption.Size = new Size(138, 25);
            lblOption.TabIndex = 9;
            lblOption.Text = "Pick up Option";
            // 
            // btnNext
            // 
            btnNext.BackColor = Color.MistyRose;
            btnNext.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnNext.Location = new Point(549, 373);
            btnNext.Name = "btnNext";
            btnNext.Size = new Size(112, 34);
            btnNext.TabIndex = 10;
            btnNext.Text = "Next";
            btnNext.UseVisualStyleBackColor = false;
            btnNext.Click += btnNext_Click;
            // 
            // radioDelivery
            // 
            radioDelivery.AutoSize = true;
            radioDelivery.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            radioDelivery.Location = new Point(197, 291);
            radioDelivery.Name = "radioDelivery";
            radioDelivery.Size = new Size(113, 29);
            radioDelivery.TabIndex = 11;
            radioDelivery.TabStop = true;
            radioDelivery.Text = "Delivery ";
            radioDelivery.UseVisualStyleBackColor = true;
            // 
            // radioPickup
            // 
            radioPickup.AutoSize = true;
            radioPickup.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            radioPickup.Location = new Point(391, 291);
            radioPickup.Name = "radioPickup";
            radioPickup.Size = new Size(99, 29);
            radioPickup.TabIndex = 12;
            radioPickup.TabStop = true;
            radioPickup.Text = "Pick up";
            radioPickup.UseVisualStyleBackColor = true;
            // 
            // lblAddress
            // 
            lblAddress.AutoSize = true;
            lblAddress.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAddress.Location = new Point(21, 357);
            lblAddress.Name = "lblAddress";
            lblAddress.Size = new Size(69, 25);
            lblAddress.TabIndex = 13;
            lblAddress.Text = "Adress";
            // 
            // tblAddress
            // 
            tblAddress.Location = new Point(154, 351);
            tblAddress.Name = "tblAddress";
            tblAddress.Size = new Size(150, 31);
            tblAddress.TabIndex = 14;
            // 
            // pnlOrderDetail
            // 
            pnlOrderDetail.Controls.Add(pnlSalseOrderDetail);
            pnlOrderDetail.Controls.Add(tblAddress);
            pnlOrderDetail.Controls.Add(lblAddress);
            pnlOrderDetail.Controls.Add(radioPickup);
            pnlOrderDetail.Controls.Add(radioDelivery);
            pnlOrderDetail.Controls.Add(btnNext);
            pnlOrderDetail.Controls.Add(lblOption);
            pnlOrderDetail.Controls.Add(dateTimePickerOfPickup);
            pnlOrderDetail.Controls.Add(lblPickUp);
            pnlOrderDetail.Controls.Add(dateTimePickerOforder);
            pnlOrderDetail.Controls.Add(lblOrderdate);
            pnlOrderDetail.Controls.Add(tblId);
            pnlOrderDetail.Controls.Add(lblI);
            pnlOrderDetail.Controls.Add(btnSearch);
            pnlOrderDetail.Controls.Add(tblSearch);
            pnlOrderDetail.Controls.Add(lblSearch);
            pnlOrderDetail.Location = new Point(48, 12);
            pnlOrderDetail.Name = "pnlOrderDetail";
            pnlOrderDetail.Size = new Size(720, 426);
            pnlOrderDetail.TabIndex = 0;
            // 
            // pnlSalseOrderDetail
            // 
            pnlSalseOrderDetail.Controls.Add(btnCancle);
            pnlSalseOrderDetail.Controls.Add(btnBack);
            pnlSalseOrderDetail.Controls.Add(btnSubmit2);
            pnlSalseOrderDetail.Controls.Add(dataGridViewoforderinsert);
            pnlSalseOrderDetail.Location = new Point(3, 3);
            pnlSalseOrderDetail.Name = "pnlSalseOrderDetail";
            pnlSalseOrderDetail.Size = new Size(714, 420);
            pnlSalseOrderDetail.TabIndex = 15;
            // 
            // btnCancle
            // 
            btnCancle.BackColor = Color.MistyRose;
            btnCancle.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCancle.Location = new Point(287, 377);
            btnCancle.Name = "btnCancle";
            btnCancle.Size = new Size(112, 34);
            btnCancle.TabIndex = 3;
            btnCancle.Text = "Cancel";
            btnCancle.UseVisualStyleBackColor = false;
            btnCancle.Click += btnCancle_Click;
            // 
            // btnBack
            // 
            btnBack.BackColor = Color.MistyRose;
            btnBack.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnBack.Location = new Point(25, 377);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(112, 34);
            btnBack.TabIndex = 2;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = false;
            btnBack.Click += btnBack_Click;
            // 
            // btnSubmit2
            // 
            btnSubmit2.BackColor = Color.MistyRose;
            btnSubmit2.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSubmit2.Location = new Point(589, 377);
            btnSubmit2.Name = "btnSubmit2";
            btnSubmit2.Size = new Size(112, 34);
            btnSubmit2.TabIndex = 1;
            btnSubmit2.Text = "Submit";
            btnSubmit2.UseVisualStyleBackColor = false;
            btnSubmit2.Click += btnSubmit2_Click;
            // 
            // dataGridViewoforderinsert
            // 
            dataGridViewoforderinsert.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewoforderinsert.Location = new Point(18, 30);
            dataGridViewoforderinsert.Name = "dataGridViewoforderinsert";
            dataGridViewoforderinsert.RowHeadersWidth = 62;
            dataGridViewoforderinsert.Size = new Size(640, 334);
            dataGridViewoforderinsert.TabIndex = 0;
            // 
            // ReturningCustomer
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(800, 450);
            Controls.Add(pnlOrderDetail);
            MinimizeBox = false;
            Name = "ReturningCustomer";
            Text = " Sales Order ";
            pnlOrderDetail.ResumeLayout(false);
            pnlOrderDetail.PerformLayout();
            pnlSalseOrderDetail.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewoforderinsert).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Label lblSearch;
        private TextBox tblSearch;
        private Button btnSearch;
        private Label lblI;
        private TextBox tblId;
        private Label lblOrderdate;
        private DateTimePicker dateTimePickerOforder;
        private Label lblPickUp;
        private DateTimePicker dateTimePickerOfPickup;
        private Label lblOption;
        private Button btnNext;
        private RadioButton radioDelivery;
        private RadioButton radioPickup;
        private Label lblAddress;
        private TextBox tblAddress;
        private Panel pnlOrderDetail;
        private Panel pnlSalseOrderDetail;
        private DataGridView dataGridViewoforderinsert;
        private Button btnBack;
        private Button btnSubmit2;
        private Button btnCancle;
    }
}