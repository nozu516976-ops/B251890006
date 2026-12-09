namespace LibraryApp.Forms
{
    partial class BurtgelForm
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
            components = new System.ComponentModel.Container();
            lblGarchig = new System.Windows.Forms.Label();
            lblNer = new System.Windows.Forms.Label();
            lblNuutsUg = new System.Windows.Forms.Label();
            lblNuutsUgDavtakh = new System.Windows.Forms.Label();
            txtNer = new System.Windows.Forms.TextBox();
            txtNuutsUg = new System.Windows.Forms.TextBox();
            txtNuutsUgDavtakh = new System.Windows.Forms.TextBox();
            btnBurtgeh = new System.Windows.Forms.Button();
            btnBolikh = new System.Windows.Forms.Button();
            aldaaZaagch = new System.Windows.Forms.ErrorProvider(components);
            ((System.ComponentModel.ISupportInitialize)aldaaZaagch).BeginInit();
            SuspendLayout();
            // 
            // lblGarchig
            // 
            lblGarchig.AutoSize = true;
            lblGarchig.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            lblGarchig.ForeColor = System.Drawing.Color.SteelBlue;
            lblGarchig.Location = new System.Drawing.Point(20, 15);
            lblGarchig.Name = "lblGarchig";
            lblGarchig.Size = new System.Drawing.Size(273, 36);
            lblGarchig.TabIndex = 0;
            lblGarchig.Text = "Шинэ бүртгэл үүсгэх";
            // 
            // lblNer
            // 
            lblNer.AutoSize = true;
            lblNer.Location = new System.Drawing.Point(20, 63);
            lblNer.Name = "lblNer";
            lblNer.Size = new System.Drawing.Size(179, 28);
            lblNer.TabIndex = 1;
            lblNer.Text = "Хэрэглэгчийн нэр:";
            // 
            // lblNuutsUg
            // 
            lblNuutsUg.AutoSize = true;
            lblNuutsUg.Location = new System.Drawing.Point(20, 103);
            lblNuutsUg.Name = "lblNuutsUg";
            lblNuutsUg.Size = new System.Drawing.Size(85, 28);
            lblNuutsUg.TabIndex = 2;
            lblNuutsUg.Text = "Нууц үг:";
            // 
            // lblNuutsUgDavtakh
            // 
            lblNuutsUgDavtakh.AutoSize = true;
            lblNuutsUgDavtakh.Location = new System.Drawing.Point(20, 143);
            lblNuutsUgDavtakh.Name = "lblNuutsUgDavtakh";
            lblNuutsUgDavtakh.Size = new System.Drawing.Size(149, 28);
            lblNuutsUgDavtakh.TabIndex = 3;
            lblNuutsUgDavtakh.Text = "Нууц үг давтах:";
            // 
            // txtNer
            // 
            txtNer.Location = new System.Drawing.Point(160, 60);
            txtNer.MaxLength = 50;
            txtNer.Name = "txtNer";
            txtNer.Size = new System.Drawing.Size(200, 34);
            txtNer.TabIndex = 0;
            // 
            // txtNuutsUg
            // 
            txtNuutsUg.Location = new System.Drawing.Point(160, 100);
            txtNuutsUg.Name = "txtNuutsUg";
            txtNuutsUg.Size = new System.Drawing.Size(200, 34);
            txtNuutsUg.TabIndex = 1;
            txtNuutsUg.UseSystemPasswordChar = true;
            // 
            // txtNuutsUgDavtakh
            // 
            txtNuutsUgDavtakh.Location = new System.Drawing.Point(160, 140);
            txtNuutsUgDavtakh.Name = "txtNuutsUgDavtakh";
            txtNuutsUgDavtakh.Size = new System.Drawing.Size(200, 34);
            txtNuutsUgDavtakh.TabIndex = 2;
            txtNuutsUgDavtakh.UseSystemPasswordChar = true;
            // 
            // btnBurtgeh
            // 
            btnBurtgeh.BackColor = System.Drawing.Color.SeaGreen;
            btnBurtgeh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnBurtgeh.ForeColor = System.Drawing.Color.White;
            btnBurtgeh.Location = new System.Drawing.Point(160, 195);
            btnBurtgeh.Name = "btnBurtgeh";
            btnBurtgeh.Size = new System.Drawing.Size(115, 34);
            btnBurtgeh.TabIndex = 3;
            btnBurtgeh.Text = "Бүртгүүлэх";
            btnBurtgeh.UseVisualStyleBackColor = false;
            btnBurtgeh.Click += BtnBurtgeh_Click;
            // 
            // btnBolikh
            // 
            btnBolikh.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            btnBolikh.Location = new System.Drawing.Point(295, 195);
            btnBolikh.Name = "btnBolikh";
            btnBolikh.Size = new System.Drawing.Size(95, 34);
            btnBolikh.TabIndex = 4;
            btnBolikh.Text = "Болих";
            btnBolikh.UseVisualStyleBackColor = true;
            // 
            // aldaaZaagch
            // 
            aldaaZaagch.ContainerControl = this;
            // 
            // BurtgelForm
            // 
            AcceptButton = btnBurtgeh;
            CancelButton = btnBolikh;
            ClientSize = new System.Drawing.Size(423, 250);
            Controls.Add(lblGarchig);
            Controls.Add(lblNer);
            Controls.Add(lblNuutsUg);
            Controls.Add(lblNuutsUgDavtakh);
            Controls.Add(txtNer);
            Controls.Add(txtNuutsUg);
            Controls.Add(txtNuutsUgDavtakh);
            Controls.Add(btnBurtgeh);
            Controls.Add(btnBolikh);
            Font = new System.Drawing.Font("Segoe UI", 10F);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "BurtgelForm";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "Бүртгүүлэх";
            ((System.ComponentModel.ISupportInitialize)aldaaZaagch).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblGarchig;
        private System.Windows.Forms.Label lblNer;
        private System.Windows.Forms.Label lblNuutsUg;
        private System.Windows.Forms.Label lblNuutsUgDavtakh;
        private System.Windows.Forms.TextBox txtNer;
        private System.Windows.Forms.TextBox txtNuutsUg;
        private System.Windows.Forms.TextBox txtNuutsUgDavtakh;
        private System.Windows.Forms.Button btnBurtgeh;
        private System.Windows.Forms.Button btnBolikh;
        private System.Windows.Forms.ErrorProvider aldaaZaagch;
    }
}
