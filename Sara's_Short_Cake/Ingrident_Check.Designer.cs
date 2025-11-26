namespace Sara_s_Short_Cake
{
    partial class Ingrident_Check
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Ingrident_Check));
            pnlingrident = new Panel();
            btndisplay = new Button();
            btnBack = new Button();
            ingridentView = new DataGridView();
            btningred = new Button();
            pnlingrident.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)ingridentView).BeginInit();
            SuspendLayout();
            // 
            // pnlingrident
            // 
            pnlingrident.Controls.Add(btningred);
            pnlingrident.Controls.Add(btndisplay);
            pnlingrident.Controls.Add(btnBack);
            pnlingrident.Controls.Add(ingridentView);
            pnlingrident.Location = new Point(85, 27);
            pnlingrident.Name = "pnlingrident";
            pnlingrident.Size = new Size(619, 352);
            pnlingrident.TabIndex = 0;
            // 
            // btndisplay
            // 
            btndisplay.BackColor = Color.MistyRose;
            btndisplay.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btndisplay.Location = new Point(494, 302);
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
            btnBack.Location = new Point(3, 302);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(112, 34);
            btnBack.TabIndex = 1;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = false;
            btnBack.Click += btnBack_Click;
            // 
            // ingridentView
            // 
            ingridentView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            ingridentView.Location = new Point(3, 3);
            ingridentView.Name = "ingridentView";
            ingridentView.RowHeadersWidth = 62;
            ingridentView.Size = new Size(613, 234);
            ingridentView.TabIndex = 0;
            // 
            // btningred
            // 
            btningred.BackColor = Color.MistyRose;
            btningred.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btningred.Location = new Point(217, 302);
            btningred.Name = "btningred";
            btningred.Size = new Size(167, 34);
            btningred.TabIndex = 3;
            btningred.Text = "Add Ingredient";
            btningred.UseVisualStyleBackColor = false;
            btningred.Click += btningred_Click;
            // 
            // Ingrident_Check
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(800, 450);
            Controls.Add(pnlingrident);
            MaximizeBox = false;
            Name = "Ingrident_Check";
            Text = "Ingredient_Check";
            pnlingrident.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)ingridentView).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlingrident;
        private Button btnBack;
        private DataGridView ingridentView;
        private Button btndisplay;
        private Button btningred;
    }
}