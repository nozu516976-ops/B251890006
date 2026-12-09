namespace LibraryApp.Forms
{
    partial class UndsenForm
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
            this.tses = new System.Windows.Forms.MenuStrip();
            this.tsFail = new System.Windows.Forms.ToolStripMenuItem();
            this.tsKhadgalakh = new System.Windows.Forms.ToolStripMenuItem();
            this.tsGarakh = new System.Windows.Forms.ToolStripMenuItem();
            this.tsNom = new System.Windows.Forms.ToolStripMenuItem();
            this.tsNemekh = new System.Windows.Forms.ToolStripMenuItem();
            this.tsZasakh = new System.Windows.Forms.ToolStripMenuItem();
            this.tsUstgakh = new System.Windows.Forms.ToolStripMenuItem();
            this.tsZeel = new System.Windows.Forms.ToolStripMenuItem();
            this.tsZeeliinBurtgel = new System.Windows.Forms.ToolStripMenuItem();
            this.tsTuslamj = new System.Windows.Forms.ToolStripMenuItem();
            this.tsMedeelel = new System.Windows.Forms.ToolStripMenuItem();
            this.pnlDeed = new System.Windows.Forms.Panel();
            this.lblKhaikh = new System.Windows.Forms.Label();
            this.txtKhaikh = new System.Windows.Forms.TextBox();
            this.lblTorol = new System.Windows.Forms.Label();
            this.cmbShuukh = new System.Windows.Forms.ComboBox();
            this.pnlDood = new System.Windows.Forms.FlowLayoutPanel();
            this.btnNemekh = new System.Windows.Forms.Button();
            this.btnZasakh = new System.Windows.Forms.Button();
            this.btnUstgakh = new System.Windows.Forms.Button();
            this.btnZeelduulekh = new System.Windows.Forms.Button();
            this.btnZeeliinBurtgel = new System.Windows.Forms.Button();
            this.khusnegt = new System.Windows.Forms.DataGridView();
            this.tolovMor = new System.Windows.Forms.StatusStrip();
            this.lblTolov = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblKhereglegch = new System.Windows.Forms.ToolStripStatusLabel();
            this.tses.SuspendLayout();
            this.pnlDeed.SuspendLayout();
            this.pnlDood.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.khusnegt)).BeginInit();
            this.tolovMor.SuspendLayout();
            this.SuspendLayout();
            //
            // tses
            //
            this.tses.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsFail,
            this.tsNom,
            this.tsZeel,
            this.tsTuslamj});
            this.tses.Location = new System.Drawing.Point(0, 0);
            this.tses.Name = "tses";
            this.tses.Size = new System.Drawing.Size(964, 24);
            this.tses.TabIndex = 0;
            //
            // tsFail
            //
            this.tsFail.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsKhadgalakh,
            this.tsGarakh});
            this.tsFail.Name = "tsFail";
            this.tsFail.Text = "Файл";
            //
            // tsKhadgalakh
            //
            this.tsKhadgalakh.Name = "tsKhadgalakh";
            this.tsKhadgalakh.Text = "Хадгалах";
            this.tsKhadgalakh.Click += new System.EventHandler(this.TsesKhadgalakh_Click);
            //
            // tsGarakh
            //
            this.tsGarakh.Name = "tsGarakh";
            this.tsGarakh.Text = "Гарах";
            this.tsGarakh.Click += new System.EventHandler(this.TsesGarakh_Click);
            //
            // tsNom
            //
            this.tsNom.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsNemekh,
            this.tsZasakh,
            this.tsUstgakh});
            this.tsNom.Name = "tsNom";
            this.tsNom.Text = "Ном";
            //
            // tsNemekh
            //
            this.tsNemekh.Name = "tsNemekh";
            this.tsNemekh.Text = "Нэмэх";
            this.tsNemekh.Click += new System.EventHandler(this.BtnNemekh_Click);
            //
            // tsZasakh
            //
            this.tsZasakh.Name = "tsZasakh";
            this.tsZasakh.Text = "Засах";
            this.tsZasakh.Click += new System.EventHandler(this.BtnZasakh_Click);
            //
            // tsUstgakh
            //
            this.tsUstgakh.Name = "tsUstgakh";
            this.tsUstgakh.Text = "Устгах";
            this.tsUstgakh.Click += new System.EventHandler(this.BtnUstgakh_Click);
            //
            // tsZeel
            //
            this.tsZeel.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsZeeliinBurtgel});
            this.tsZeel.Name = "tsZeel";
            this.tsZeel.Text = "Зээл";
            //
            // tsZeeliinBurtgel
            //
            this.tsZeeliinBurtgel.Name = "tsZeeliinBurtgel";
            this.tsZeeliinBurtgel.Text = "Зээлийн бүртгэл";
            this.tsZeeliinBurtgel.Click += new System.EventHandler(this.BtnZeeliinBurtgel_Click);
            //
            // tsTuslamj
            //
            this.tsTuslamj.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsMedeelel});
            this.tsTuslamj.Name = "tsTuslamj";
            this.tsTuslamj.Text = "Тусламж";
            //
            // tsMedeelel
            //
            this.tsMedeelel.Name = "tsMedeelel";
            this.tsMedeelel.Text = "Мэдээлэл";
            this.tsMedeelel.Click += new System.EventHandler(this.TsesMedeelel_Click);
            //
            // pnlDeed
            //
            this.pnlDeed.Controls.Add(this.lblKhaikh);
            this.pnlDeed.Controls.Add(this.txtKhaikh);
            this.pnlDeed.Controls.Add(this.lblTorol);
            this.pnlDeed.Controls.Add(this.cmbShuukh);
            this.pnlDeed.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlDeed.Location = new System.Drawing.Point(0, 24);
            this.pnlDeed.Name = "pnlDeed";
            this.pnlDeed.Size = new System.Drawing.Size(964, 48);
            this.pnlDeed.TabIndex = 1;
            //
            // lblKhaikh
            //
            this.lblKhaikh.AutoSize = true;
            this.lblKhaikh.Location = new System.Drawing.Point(12, 15);
            this.lblKhaikh.Name = "lblKhaikh";
            this.lblKhaikh.Text = "Хайх:";
            //
            // txtKhaikh
            //
            this.txtKhaikh.Location = new System.Drawing.Point(65, 12);
            this.txtKhaikh.Name = "txtKhaikh";
            this.txtKhaikh.Size = new System.Drawing.Size(250, 25);
            this.txtKhaikh.TabIndex = 0;
            this.txtKhaikh.TextChanged += new System.EventHandler(this.Shuult_Oorchlogdson);
            //
            // lblTorol
            //
            this.lblTorol.AutoSize = true;
            this.lblTorol.Location = new System.Drawing.Point(335, 15);
            this.lblTorol.Name = "lblTorol";
            this.lblTorol.Text = "Төрөл:";
            //
            // cmbShuukh
            //
            this.cmbShuukh.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbShuukh.Items.AddRange(new object[] {
            "Бүгд",
            "Уран зохиол",
            "Шинжлэх ухаан",
            "Түүх",
            "Хүүхдийн",
            "Програмчлал",
            "Бусад"});
            this.cmbShuukh.Location = new System.Drawing.Point(395, 12);
            this.cmbShuukh.Name = "cmbShuukh";
            this.cmbShuukh.Size = new System.Drawing.Size(180, 25);
            this.cmbShuukh.TabIndex = 1;
            this.cmbShuukh.SelectedIndexChanged += new System.EventHandler(this.Shuult_Oorchlogdson);
            //
            // pnlDood
            //
            this.pnlDood.Controls.Add(this.btnNemekh);
            this.pnlDood.Controls.Add(this.btnZasakh);
            this.pnlDood.Controls.Add(this.btnUstgakh);
            this.pnlDood.Controls.Add(this.btnZeelduulekh);
            this.pnlDood.Controls.Add(this.btnZeeliinBurtgel);
            this.pnlDood.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlDood.Location = new System.Drawing.Point(0, 507);
            this.pnlDood.Name = "pnlDood";
            this.pnlDood.Padding = new System.Windows.Forms.Padding(8);
            this.pnlDood.Size = new System.Drawing.Size(964, 52);
            this.pnlDood.TabIndex = 3;
            //
            // btnNemekh
            //
            this.btnNemekh.BackColor = System.Drawing.Color.SeaGreen;
            this.btnNemekh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNemekh.ForeColor = System.Drawing.Color.White;
            this.btnNemekh.Name = "btnNemekh";
            this.btnNemekh.Size = new System.Drawing.Size(140, 34);
            this.btnNemekh.TabIndex = 0;
            this.btnNemekh.Text = "Нэмэх";
            this.btnNemekh.UseVisualStyleBackColor = false;
            this.btnNemekh.Click += new System.EventHandler(this.BtnNemekh_Click);
            //
            // btnZasakh
            //
            this.btnZasakh.BackColor = System.Drawing.Color.SteelBlue;
            this.btnZasakh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnZasakh.ForeColor = System.Drawing.Color.White;
            this.btnZasakh.Name = "btnZasakh";
            this.btnZasakh.Size = new System.Drawing.Size(140, 34);
            this.btnZasakh.TabIndex = 1;
            this.btnZasakh.Text = "Засах";
            this.btnZasakh.UseVisualStyleBackColor = false;
            this.btnZasakh.Click += new System.EventHandler(this.BtnZasakh_Click);
            //
            // btnUstgakh
            //
            this.btnUstgakh.BackColor = System.Drawing.Color.IndianRed;
            this.btnUstgakh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUstgakh.ForeColor = System.Drawing.Color.White;
            this.btnUstgakh.Name = "btnUstgakh";
            this.btnUstgakh.Size = new System.Drawing.Size(140, 34);
            this.btnUstgakh.TabIndex = 2;
            this.btnUstgakh.Text = "Устгах";
            this.btnUstgakh.UseVisualStyleBackColor = false;
            this.btnUstgakh.Click += new System.EventHandler(this.BtnUstgakh_Click);
            //
            // btnZeelduulekh
            //
            this.btnZeelduulekh.BackColor = System.Drawing.Color.DarkOrange;
            this.btnZeelduulekh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnZeelduulekh.ForeColor = System.Drawing.Color.White;
            this.btnZeelduulekh.Name = "btnZeelduulekh";
            this.btnZeelduulekh.Size = new System.Drawing.Size(140, 34);
            this.btnZeelduulekh.TabIndex = 3;
            this.btnZeelduulekh.Text = "Зээлдүүлэх";
            this.btnZeelduulekh.UseVisualStyleBackColor = false;
            this.btnZeelduulekh.Click += new System.EventHandler(this.BtnZeelduulekh_Click);
            //
            // btnZeeliinBurtgel
            //
            this.btnZeeliinBurtgel.BackColor = System.Drawing.Color.SlateGray;
            this.btnZeeliinBurtgel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnZeeliinBurtgel.ForeColor = System.Drawing.Color.White;
            this.btnZeeliinBurtgel.Name = "btnZeeliinBurtgel";
            this.btnZeeliinBurtgel.Size = new System.Drawing.Size(140, 34);
            this.btnZeeliinBurtgel.TabIndex = 4;
            this.btnZeeliinBurtgel.Text = "Зээлийн бүртгэл";
            this.btnZeeliinBurtgel.UseVisualStyleBackColor = false;
            this.btnZeeliinBurtgel.Click += new System.EventHandler(this.BtnZeeliinBurtgel_Click);
            //
            // khusnegt
            //
            this.khusnegt.AllowUserToAddRows = false;
            this.khusnegt.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.khusnegt.BackgroundColor = System.Drawing.Color.White;
            this.khusnegt.Dock = System.Windows.Forms.DockStyle.Fill;
            this.khusnegt.Location = new System.Drawing.Point(0, 72);
            this.khusnegt.MultiSelect = false;
            this.khusnegt.Name = "khusnegt";
            this.khusnegt.ReadOnly = true;
            this.khusnegt.RowHeadersVisible = false;
            this.khusnegt.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.khusnegt.Size = new System.Drawing.Size(964, 435);
            this.khusnegt.TabIndex = 2;
            this.khusnegt.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.Khusnegt_CellDoubleClick);
            //
            // tolovMor
            //
            this.tolovMor.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.lblTolov,
            this.lblKhereglegch});
            this.tolovMor.Location = new System.Drawing.Point(0, 559);
            this.tolovMor.Name = "tolovMor";
            this.tolovMor.Size = new System.Drawing.Size(964, 22);
            this.tolovMor.TabIndex = 4;
            //
            // lblTolov
            //
            this.lblTolov.Name = "lblTolov";
            this.lblTolov.Spring = true;
            this.lblTolov.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblKhereglegch
            //
            this.lblKhereglegch.Name = "lblKhereglegch";
            this.lblKhereglegch.Text = "Хэрэглэгч:";
            //
            // UndsenForm
            //
            this.ClientSize = new System.Drawing.Size(964, 581);
            this.Controls.Add(this.khusnegt);
            this.Controls.Add(this.pnlDeed);
            this.Controls.Add(this.pnlDood);
            this.Controls.Add(this.tolovMor);
            this.Controls.Add(this.tses);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.MainMenuStrip = this.tses;
            this.Name = "UndsenForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Номын сангийн бүртгэлийн систем";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.UndsenForm_FormClosing);
            this.tses.ResumeLayout(false);
            this.tses.PerformLayout();
            this.pnlDeed.ResumeLayout(false);
            this.pnlDeed.PerformLayout();
            this.pnlDood.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.khusnegt)).EndInit();
            this.tolovMor.ResumeLayout(false);
            this.tolovMor.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.MenuStrip tses;
        private System.Windows.Forms.ToolStripMenuItem tsFail;
        private System.Windows.Forms.ToolStripMenuItem tsKhadgalakh;
        private System.Windows.Forms.ToolStripMenuItem tsGarakh;
        private System.Windows.Forms.ToolStripMenuItem tsNom;
        private System.Windows.Forms.ToolStripMenuItem tsNemekh;
        private System.Windows.Forms.ToolStripMenuItem tsZasakh;
        private System.Windows.Forms.ToolStripMenuItem tsUstgakh;
        private System.Windows.Forms.ToolStripMenuItem tsZeel;
        private System.Windows.Forms.ToolStripMenuItem tsZeeliinBurtgel;
        private System.Windows.Forms.ToolStripMenuItem tsTuslamj;
        private System.Windows.Forms.ToolStripMenuItem tsMedeelel;
        private System.Windows.Forms.Panel pnlDeed;
        private System.Windows.Forms.Label lblKhaikh;
        private System.Windows.Forms.TextBox txtKhaikh;
        private System.Windows.Forms.Label lblTorol;
        private System.Windows.Forms.ComboBox cmbShuukh;
        private System.Windows.Forms.FlowLayoutPanel pnlDood;
        private System.Windows.Forms.Button btnNemekh;
        private System.Windows.Forms.Button btnZasakh;
        private System.Windows.Forms.Button btnUstgakh;
        private System.Windows.Forms.Button btnZeelduulekh;
        private System.Windows.Forms.Button btnZeeliinBurtgel;
        private System.Windows.Forms.DataGridView khusnegt;
        private System.Windows.Forms.StatusStrip tolovMor;
        private System.Windows.Forms.ToolStripStatusLabel lblTolov;
        private System.Windows.Forms.ToolStripStatusLabel lblKhereglegch;
    }
}
