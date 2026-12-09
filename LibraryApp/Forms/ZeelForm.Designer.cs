namespace LibraryApp.Forms
{
    partial class ZeelForm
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
            this.grpShineZeel = new System.Windows.Forms.GroupBox();
            this.lblNom = new System.Windows.Forms.Label();
            this.cmbNom = new System.Windows.Forms.ComboBox();
            this.lblUnshigch = new System.Windows.Forms.Label();
            this.txtUnshigch = new System.Windows.Forms.TextBox();
            this.lblUtas = new System.Windows.Forms.Label();
            this.txtUtas = new System.Windows.Forms.TextBox();
            this.lblButsaakhOgnoo = new System.Windows.Forms.Label();
            this.dtButsaakh = new System.Windows.Forms.DateTimePicker();
            this.btnZeelduulekh = new System.Windows.Forms.Button();
            this.pnlUdirdlaga = new System.Windows.Forms.Panel();
            this.chkIdevkhtei = new System.Windows.Forms.CheckBox();
            this.btnButsaanAvakh = new System.Windows.Forms.Button();
            this.lblTailbar = new System.Windows.Forms.Label();
            this.khusnegt = new System.Windows.Forms.DataGridView();
            this.grpShineZeel.SuspendLayout();
            this.pnlUdirdlaga.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.khusnegt)).BeginInit();
            this.SuspendLayout();
            //
            // grpShineZeel
            //
            this.grpShineZeel.Controls.Add(this.lblNom);
            this.grpShineZeel.Controls.Add(this.cmbNom);
            this.grpShineZeel.Controls.Add(this.lblUnshigch);
            this.grpShineZeel.Controls.Add(this.txtUnshigch);
            this.grpShineZeel.Controls.Add(this.lblUtas);
            this.grpShineZeel.Controls.Add(this.txtUtas);
            this.grpShineZeel.Controls.Add(this.lblButsaakhOgnoo);
            this.grpShineZeel.Controls.Add(this.dtButsaakh);
            this.grpShineZeel.Controls.Add(this.btnZeelduulekh);
            this.grpShineZeel.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpShineZeel.Location = new System.Drawing.Point(0, 0);
            this.grpShineZeel.Name = "grpShineZeel";
            this.grpShineZeel.Size = new System.Drawing.Size(904, 150);
            this.grpShineZeel.TabIndex = 0;
            this.grpShineZeel.TabStop = false;
            this.grpShineZeel.Text = "Шинээр зээлэх";
            //
            // lblNom
            //
            this.lblNom.AutoSize = true;
            this.lblNom.Location = new System.Drawing.Point(15, 30);
            this.lblNom.Name = "lblNom";
            this.lblNom.Text = "Ном:";
            //
            // cmbNom
            //
            this.cmbNom.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbNom.Location = new System.Drawing.Point(110, 27);
            this.cmbNom.Name = "cmbNom";
            this.cmbNom.Size = new System.Drawing.Size(320, 25);
            this.cmbNom.TabIndex = 0;
            //
            // lblUnshigch
            //
            this.lblUnshigch.AutoSize = true;
            this.lblUnshigch.Location = new System.Drawing.Point(15, 65);
            this.lblUnshigch.Name = "lblUnshigch";
            this.lblUnshigch.Text = "Уншигч:";
            //
            // txtUnshigch
            //
            this.txtUnshigch.Location = new System.Drawing.Point(110, 62);
            this.txtUnshigch.Name = "txtUnshigch";
            this.txtUnshigch.Size = new System.Drawing.Size(320, 25);
            this.txtUnshigch.TabIndex = 1;
            //
            // lblUtas
            //
            this.lblUtas.AutoSize = true;
            this.lblUtas.Location = new System.Drawing.Point(15, 100);
            this.lblUtas.Name = "lblUtas";
            this.lblUtas.Text = "Утас:";
            //
            // txtUtas
            //
            this.txtUtas.Location = new System.Drawing.Point(110, 97);
            this.txtUtas.MaxLength = 8;
            this.txtUtas.Name = "txtUtas";
            this.txtUtas.Size = new System.Drawing.Size(150, 25);
            this.txtUtas.TabIndex = 2;
            this.txtUtas.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.TxtUtas_KeyPress);
            //
            // lblButsaakhOgnoo
            //
            this.lblButsaakhOgnoo.AutoSize = true;
            this.lblButsaakhOgnoo.Location = new System.Drawing.Point(460, 30);
            this.lblButsaakhOgnoo.Name = "lblButsaakhOgnoo";
            this.lblButsaakhOgnoo.Text = "Буцаах огноо:";
            //
            // dtButsaakh
            //
            this.dtButsaakh.CustomFormat = "yyyy-MM-dd";
            this.dtButsaakh.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtButsaakh.Location = new System.Drawing.Point(570, 27);
            this.dtButsaakh.Name = "dtButsaakh";
            this.dtButsaakh.Size = new System.Drawing.Size(150, 25);
            this.dtButsaakh.TabIndex = 3;
            //
            // btnZeelduulekh
            //
            this.btnZeelduulekh.BackColor = System.Drawing.Color.DarkOrange;
            this.btnZeelduulekh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnZeelduulekh.ForeColor = System.Drawing.Color.White;
            this.btnZeelduulekh.Location = new System.Drawing.Point(570, 85);
            this.btnZeelduulekh.Name = "btnZeelduulekh";
            this.btnZeelduulekh.Size = new System.Drawing.Size(150, 36);
            this.btnZeelduulekh.TabIndex = 4;
            this.btnZeelduulekh.Text = "Зээлдүүлэх";
            this.btnZeelduulekh.UseVisualStyleBackColor = false;
            this.btnZeelduulekh.Click += new System.EventHandler(this.BtnZeelduulekh_Click);
            //
            // pnlUdirdlaga
            //
            this.pnlUdirdlaga.Controls.Add(this.chkIdevkhtei);
            this.pnlUdirdlaga.Controls.Add(this.btnButsaanAvakh);
            this.pnlUdirdlaga.Controls.Add(this.lblTailbar);
            this.pnlUdirdlaga.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlUdirdlaga.Location = new System.Drawing.Point(0, 150);
            this.pnlUdirdlaga.Name = "pnlUdirdlaga";
            this.pnlUdirdlaga.Size = new System.Drawing.Size(904, 44);
            this.pnlUdirdlaga.TabIndex = 1;
            //
            // chkIdevkhtei
            //
            this.chkIdevkhtei.AutoSize = true;
            this.chkIdevkhtei.Checked = true;
            this.chkIdevkhtei.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkIdevkhtei.Location = new System.Drawing.Point(12, 12);
            this.chkIdevkhtei.Name = "chkIdevkhtei";
            this.chkIdevkhtei.TabIndex = 0;
            this.chkIdevkhtei.Text = "Зөвхөн буцаагаагүйг харуулах";
            this.chkIdevkhtei.UseVisualStyleBackColor = true;
            this.chkIdevkhtei.CheckedChanged += new System.EventHandler(this.ChkIdevkhtei_CheckedChanged);
            //
            // btnButsaanAvakh
            //
            this.btnButsaanAvakh.Location = new System.Drawing.Point(290, 6);
            this.btnButsaanAvakh.Name = "btnButsaanAvakh";
            this.btnButsaanAvakh.Size = new System.Drawing.Size(150, 32);
            this.btnButsaanAvakh.TabIndex = 1;
            this.btnButsaanAvakh.Text = "Ном буцаан авах";
            this.btnButsaanAvakh.UseVisualStyleBackColor = true;
            this.btnButsaanAvakh.Click += new System.EventHandler(this.BtnButsaanAvakh_Click);
            //
            // lblTailbar
            //
            this.lblTailbar.AutoSize = true;
            this.lblTailbar.ForeColor = System.Drawing.Color.Firebrick;
            this.lblTailbar.Location = new System.Drawing.Point(460, 13);
            this.lblTailbar.Name = "lblTailbar";
            this.lblTailbar.Text = "■ = хугацаа хэтэрсэн";
            //
            // khusnegt
            //
            this.khusnegt.AllowUserToAddRows = false;
            this.khusnegt.AllowUserToDeleteRows = false;
            this.khusnegt.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.khusnegt.BackgroundColor = System.Drawing.Color.White;
            this.khusnegt.Dock = System.Windows.Forms.DockStyle.Fill;
            this.khusnegt.Location = new System.Drawing.Point(0, 194);
            this.khusnegt.MultiSelect = false;
            this.khusnegt.Name = "khusnegt";
            this.khusnegt.ReadOnly = true;
            this.khusnegt.RowHeadersVisible = false;
            this.khusnegt.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.khusnegt.Size = new System.Drawing.Size(904, 347);
            this.khusnegt.TabIndex = 2;
            this.khusnegt.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.Khusnegt_CellFormatting);
            //
            // ZeelForm
            //
            this.ClientSize = new System.Drawing.Size(904, 541);
            this.Controls.Add(this.khusnegt);
            this.Controls.Add(this.pnlUdirdlaga);
            this.Controls.Add(this.grpShineZeel);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.MinimumSize = new System.Drawing.Size(800, 450);
            this.Name = "ZeelForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Зээлийн бүртгэл";
            this.grpShineZeel.ResumeLayout(false);
            this.grpShineZeel.PerformLayout();
            this.pnlUdirdlaga.ResumeLayout(false);
            this.pnlUdirdlaga.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.khusnegt)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.GroupBox grpShineZeel;
        private System.Windows.Forms.Label lblNom;
        private System.Windows.Forms.ComboBox cmbNom;
        private System.Windows.Forms.Label lblUnshigch;
        private System.Windows.Forms.TextBox txtUnshigch;
        private System.Windows.Forms.Label lblUtas;
        private System.Windows.Forms.TextBox txtUtas;
        private System.Windows.Forms.Label lblButsaakhOgnoo;
        private System.Windows.Forms.DateTimePicker dtButsaakh;
        private System.Windows.Forms.Button btnZeelduulekh;
        private System.Windows.Forms.Panel pnlUdirdlaga;
        private System.Windows.Forms.CheckBox chkIdevkhtei;
        private System.Windows.Forms.Button btnButsaanAvakh;
        private System.Windows.Forms.Label lblTailbar;
        private System.Windows.Forms.DataGridView khusnegt;
    }
}
