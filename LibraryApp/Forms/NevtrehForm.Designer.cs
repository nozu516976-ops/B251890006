namespace LibraryApp.Forms
{
    partial class NevtrehForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblGarchig = new System.Windows.Forms.Label();
            lblKhereglegch = new System.Windows.Forms.Label();
            lblNuutsUg = new System.Windows.Forms.Label();
            txtKhereglegch = new System.Windows.Forms.TextBox();
            txtNuutsUg = new System.Windows.Forms.TextBox();
            lblMedeelel = new System.Windows.Forms.Label();
            btnNevtrekh = new System.Windows.Forms.Button();
            btnBolikh = new System.Windows.Forms.Button();
            btnBurtguulekh = new System.Windows.Forms.Button();
            SuspendLayout();
            // 
            // lblGarchig
            // 
            lblGarchig.AutoSize = true;
            lblGarchig.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            lblGarchig.ForeColor = System.Drawing.Color.SteelBlue;
            lblGarchig.Location = new System.Drawing.Point(20, 15);
            lblGarchig.Name = "lblGarchig";
            lblGarchig.Size = new System.Drawing.Size(336, 38);
            lblGarchig.TabIndex = 0;
            lblGarchig.Text = "Номын сангийн систем";
            // 
            // lblKhereglegch
            // 
            lblKhereglegch.AutoSize = true;
            lblKhereglegch.Location = new System.Drawing.Point(20, 63);
            lblKhereglegch.Name = "lblKhereglegch";
            lblKhereglegch.Size = new System.Drawing.Size(105, 28);
            lblKhereglegch.TabIndex = 1;
            lblKhereglegch.Text = "Хэрэглэгч:";
            // 
            // lblNuutsUg
            // 
            lblNuutsUg.AutoSize = true;
            lblNuutsUg.Location = new System.Drawing.Point(20, 98);
            lblNuutsUg.Name = "lblNuutsUg";
            lblNuutsUg.Size = new System.Drawing.Size(85, 28);
            lblNuutsUg.TabIndex = 2;
            lblNuutsUg.Text = "Нууц үг:";
            // 
            // txtKhereglegch
            // 
            txtKhereglegch.Location = new System.Drawing.Point(120, 60);
            txtKhereglegch.MaxLength = 50;
            txtKhereglegch.Name = "txtKhereglegch";
            txtKhereglegch.Size = new System.Drawing.Size(200, 34);
            txtKhereglegch.TabIndex = 0;
            // 
            // txtNuutsUg
            // 
            txtNuutsUg.Location = new System.Drawing.Point(120, 95);
            txtNuutsUg.Name = "txtNuutsUg";
            txtNuutsUg.Size = new System.Drawing.Size(200, 34);
            txtNuutsUg.TabIndex = 1;
            txtNuutsUg.UseSystemPasswordChar = true;
            // 
            // lblMedeelel
            // 
            lblMedeelel.AutoSize = true;
            lblMedeelel.ForeColor = System.Drawing.Color.Red;
            lblMedeelel.Location = new System.Drawing.Point(20, 135);
            lblMedeelel.Name = "lblMedeelel";
            lblMedeelel.Size = new System.Drawing.Size(0, 28);
            lblMedeelel.TabIndex = 3;
            // 
            // btnNevtrekh
            // 
            btnNevtrekh.Location = new System.Drawing.Point(120, 165);
            btnNevtrekh.Name = "btnNevtrekh";
            btnNevtrekh.Size = new System.Drawing.Size(95, 32);
            btnNevtrekh.TabIndex = 2;
            btnNevtrekh.Text = "Нэвтрэх";
            btnNevtrekh.UseVisualStyleBackColor = true;
            btnNevtrekh.Click += BtnNevtrekh_Click;
            // 
            // btnBolikh
            // 
            btnBolikh.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            btnBolikh.Location = new System.Drawing.Point(225, 165);
            btnBolikh.Name = "btnBolikh";
            btnBolikh.Size = new System.Drawing.Size(95, 32);
            btnBolikh.TabIndex = 3;
            btnBolikh.Text = "Болих";
            btnBolikh.UseVisualStyleBackColor = true;
            // 
            // btnBurtguulekh
            // 
            btnBurtguulekh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnBurtguulekh.ForeColor = System.Drawing.Color.SteelBlue;
            btnBurtguulekh.Location = new System.Drawing.Point(120, 207);
            btnBurtguulekh.Name = "btnBurtguulekh";
            btnBurtguulekh.Size = new System.Drawing.Size(200, 30);
            btnBurtguulekh.TabIndex = 4;
            btnBurtguulekh.Text = "Шинэ бүртгэл үүсгэх";
            btnBurtguulekh.UseVisualStyleBackColor = true;
            btnBurtguulekh.Click += BtnBurtguulekh_Click;
            // 
            // NevtrehForm
            // 
            AcceptButton = btnNevtrekh;
            CancelButton = btnBolikh;
            ClientSize = new System.Drawing.Size(350, 255);
            Controls.Add(lblGarchig);
            Controls.Add(lblKhereglegch);
            Controls.Add(lblNuutsUg);
            Controls.Add(txtKhereglegch);
            Controls.Add(txtNuutsUg);
            Controls.Add(lblMedeelel);
            Controls.Add(btnNevtrekh);
            Controls.Add(btnBolikh);
            Controls.Add(btnBurtguulekh);
            Font = new System.Drawing.Font("Segoe UI", 10F);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "NevtrehForm";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "Нэвтрэх";
            Load += NevtrehForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblGarchig;
        private System.Windows.Forms.Label lblKhereglegch;
        private System.Windows.Forms.Label lblNuutsUg;
        private System.Windows.Forms.TextBox txtKhereglegch;
        private System.Windows.Forms.TextBox txtNuutsUg;
        private System.Windows.Forms.Label lblMedeelel;
        private System.Windows.Forms.Button btnNevtrekh;
        private System.Windows.Forms.Button btnBolikh;
        private System.Windows.Forms.Button btnBurtguulekh;
    }
}
