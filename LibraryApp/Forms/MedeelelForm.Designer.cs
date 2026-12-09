namespace LibraryApp.Forms
{
    partial class MedeelelForm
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
            lblMedeelel = new System.Windows.Forms.Label();
            btnKhaakh = new System.Windows.Forms.Button();
            SuspendLayout();
            // 
            // lblGarchig
            // 
            lblGarchig.AutoSize = true;
            lblGarchig.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            lblGarchig.ForeColor = System.Drawing.Color.SteelBlue;
            lblGarchig.Location = new System.Drawing.Point(20, 20);
            lblGarchig.Name = "lblGarchig";
            lblGarchig.Size = new System.Drawing.Size(461, 36);
            lblGarchig.TabIndex = 0;
            lblGarchig.Text = "Номын сангийн бүртгэлийн систем";
            // 
            // lblMedeelel
            // 
            lblMedeelel.AutoSize = true;
            lblMedeelel.Location = new System.Drawing.Point(22, 60);
            lblMedeelel.Name = "lblMedeelel";
            lblMedeelel.Size = new System.Drawing.Size(266, 112);
            lblMedeelel.TabIndex = 1;
            lblMedeelel.Text = "Хувилбар: 1.0\r\nХэл: C#, Windows Forms\r\n\r\nБоловсруулсан: [GNominzul";
            lblMedeelel.Click += lblMedeelel_Click;
            // 
            // btnKhaakh
            // 
            btnKhaakh.DialogResult = System.Windows.Forms.DialogResult.OK;
            btnKhaakh.Location = new System.Drawing.Point(280, 200);
            btnKhaakh.Name = "btnKhaakh";
            btnKhaakh.Size = new System.Drawing.Size(100, 32);
            btnKhaakh.TabIndex = 0;
            btnKhaakh.Text = "Хаах";
            btnKhaakh.UseVisualStyleBackColor = true;
            // 
            // MedeelelForm
            // 
            AcceptButton = btnKhaakh;
            CancelButton = btnKhaakh;
            ClientSize = new System.Drawing.Size(400, 250);
            Controls.Add(lblGarchig);
            Controls.Add(lblMedeelel);
            Controls.Add(btnKhaakh);
            Font = new System.Drawing.Font("Segoe UI", 10F);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "MedeelelForm";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "Мэдээлэл";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblGarchig;
        private System.Windows.Forms.Label lblMedeelel;
        private System.Windows.Forms.Button btnKhaakh;
    }
}
