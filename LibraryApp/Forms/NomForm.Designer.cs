namespace LibraryApp.Forms
{
    partial class NomForm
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
            lblNer = new System.Windows.Forms.Label();
            lblZokhiogch = new System.Windows.Forms.Label();
            lblOn = new System.Windows.Forms.Label();
            lblTorol = new System.Windows.Forms.Label();
            lblToo = new System.Windows.Forms.Label();
            txtNer = new System.Windows.Forms.TextBox();
            txtZokhiogch = new System.Windows.Forms.TextBox();
            numOn = new System.Windows.Forms.NumericUpDown();
            cmbTorol = new System.Windows.Forms.ComboBox();
            numToo = new System.Windows.Forms.NumericUpDown();
            btnKhadgalakh = new System.Windows.Forms.Button();
            btnBolikh = new System.Windows.Forms.Button();
            aldaaZaagch = new System.Windows.Forms.ErrorProvider(components);
            ((System.ComponentModel.ISupportInitialize)numOn).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numToo).BeginInit();
            ((System.ComponentModel.ISupportInitialize)aldaaZaagch).BeginInit();
            SuspendLayout();
            // 
            // lblNer
            // 
            lblNer.AutoSize = true;
            lblNer.Location = new System.Drawing.Point(20, 23);
            lblNer.Name = "lblNer";
            lblNer.Size = new System.Drawing.Size(120, 28);
            lblNer.TabIndex = 0;
            lblNer.Text = "Номын нэр:";
            // 
            // lblZokhiogch
            // 
            lblZokhiogch.AutoSize = true;
            lblZokhiogch.Location = new System.Drawing.Point(20, 65);
            lblZokhiogch.Name = "lblZokhiogch";
            lblZokhiogch.Size = new System.Drawing.Size(91, 28);
            lblZokhiogch.TabIndex = 1;
            lblZokhiogch.Text = "Зохиогч:";
            // 
            // lblOn
            // 
            lblOn.AutoSize = true;
            lblOn.Location = new System.Drawing.Point(20, 107);
            lblOn.Name = "lblOn";
            lblOn.Size = new System.Drawing.Size(127, 28);
            lblOn.TabIndex = 2;
            lblOn.Text = "Хэвлэсэн он:";
            // 
            // lblTorol
            // 
            lblTorol.AutoSize = true;
            lblTorol.Location = new System.Drawing.Point(20, 149);
            lblTorol.Name = "lblTorol";
            lblTorol.Size = new System.Drawing.Size(73, 28);
            lblTorol.TabIndex = 3;
            lblTorol.Text = "Төрөл:";
            // 
            // lblToo
            // 
            lblToo.AutoSize = true;
            lblToo.Location = new System.Drawing.Point(20, 191);
            lblToo.Name = "lblToo";
            lblToo.Size = new System.Drawing.Size(97, 28);
            lblToo.TabIndex = 4;
            lblToo.Text = "Үлдэгдэл:";
            // 
            // txtNer
            // 
            txtNer.Location = new System.Drawing.Point(150, 20);
            txtNer.Name = "txtNer";
            txtNer.Size = new System.Drawing.Size(240, 34);
            txtNer.TabIndex = 0;
            // 
            // txtZokhiogch
            // 
            txtZokhiogch.Location = new System.Drawing.Point(150, 62);
            txtZokhiogch.Name = "txtZokhiogch";
            txtZokhiogch.Size = new System.Drawing.Size(240, 34);
            txtZokhiogch.TabIndex = 1;
            // 
            // numOn
            // 
            numOn.Location = new System.Drawing.Point(150, 104);
            numOn.Maximum = new decimal(new int[] { 3000, 0, 0, 0 });
            numOn.Minimum = new decimal(new int[] { 1000, 0, 0, 0 });
            numOn.Name = "numOn";
            numOn.Size = new System.Drawing.Size(240, 34);
            numOn.TabIndex = 2;
            numOn.Value = new decimal(new int[] { 2000, 0, 0, 0 });
            // 
            // cmbTorol
            // 
            cmbTorol.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cmbTorol.Items.AddRange(new object[] { "Уран зохиол", "Шинжлэх ухаан", "Түүх", "Хүүхдийн", "Програмчлал", "Бусад" });
            cmbTorol.Location = new System.Drawing.Point(150, 146);
            cmbTorol.Name = "cmbTorol";
            cmbTorol.Size = new System.Drawing.Size(240, 36);
            cmbTorol.TabIndex = 3;
            // 
            // numToo
            // 
            numToo.Location = new System.Drawing.Point(150, 188);
            numToo.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            numToo.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numToo.Name = "numToo";
            numToo.Size = new System.Drawing.Size(240, 34);
            numToo.TabIndex = 4;
            numToo.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // btnKhadgalakh
            // 
            btnKhadgalakh.Location = new System.Drawing.Point(160, 240);
            btnKhadgalakh.Name = "btnKhadgalakh";
            btnKhadgalakh.Size = new System.Drawing.Size(110, 34);
            btnKhadgalakh.TabIndex = 5;
            btnKhadgalakh.Text = "Хадгалах";
            btnKhadgalakh.UseVisualStyleBackColor = true;
            btnKhadgalakh.Click += BtnKhadgalakh_Click;
            // 
            // btnBolikh
            // 
            btnBolikh.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            btnBolikh.Location = new System.Drawing.Point(280, 240);
            btnBolikh.Name = "btnBolikh";
            btnBolikh.Size = new System.Drawing.Size(110, 34);
            btnBolikh.TabIndex = 6;
            btnBolikh.Text = "Болих";
            btnBolikh.UseVisualStyleBackColor = true;
            // 
            // aldaaZaagch
            // 
            aldaaZaagch.ContainerControl = this;
            // 
            // NomForm
            // 
            AcceptButton = btnKhadgalakh;
            CancelButton = btnBolikh;
            ClientSize = new System.Drawing.Size(420, 290);
            Controls.Add(lblNer);
            Controls.Add(txtNer);
            Controls.Add(lblZokhiogch);
            Controls.Add(txtZokhiogch);
            Controls.Add(lblOn);
            Controls.Add(numOn);
            Controls.Add(lblTorol);
            Controls.Add(cmbTorol);
            Controls.Add(lblToo);
            Controls.Add(numToo);
            Controls.Add(btnKhadgalakh);
            Controls.Add(btnBolikh);
            Font = new System.Drawing.Font("Segoe UI", 10F);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "NomForm";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "Ном";
            Load += NomForm_Load;
            ((System.ComponentModel.ISupportInitialize)numOn).EndInit();
            ((System.ComponentModel.ISupportInitialize)numToo).EndInit();
            ((System.ComponentModel.ISupportInitialize)aldaaZaagch).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblNer;
        private System.Windows.Forms.Label lblZokhiogch;
        private System.Windows.Forms.Label lblOn;
        private System.Windows.Forms.Label lblTorol;
        private System.Windows.Forms.Label lblToo;
        private System.Windows.Forms.TextBox txtNer;
        private System.Windows.Forms.TextBox txtZokhiogch;
        private System.Windows.Forms.NumericUpDown numOn;
        private System.Windows.Forms.ComboBox cmbTorol;
        private System.Windows.Forms.NumericUpDown numToo;
        private System.Windows.Forms.Button btnKhadgalakh;
        private System.Windows.Forms.Button btnBolikh;
        private System.Windows.Forms.ErrorProvider aldaaZaagch;
    }
}
