using System;
using System.Drawing;
using System.Windows.Forms;

namespace LibraryApp.Forms
{
    public class LoginForm : Form
    {
        private TextBox txtUser = new TextBox { Location = new Point(120, 60), Width = 200 };
        private TextBox txtPass = new TextBox { Location = new Point(120, 95), Width = 200, UseSystemPasswordChar = true };
        private Label lblInfo = new Label { Location = new Point(20, 135), AutoSize = true, ForeColor = Color.Red };

        public string UserName { get; private set; }

        public LoginForm()
        {
            Text = "Нэвтрэх";
            ClientSize = new Size(350, 210);
            Font = new Font("Segoe UI", 10);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterScreen;
            MaximizeBox = MinimizeBox = false;

            Button btnLogin = new Button { Text = "Нэвтрэх", Location = new Point(120, 165), Size = new Size(95, 32) };
            Button btnCancel = new Button { Text = "Болих", Location = new Point(225, 165), Size = new Size(95, 32), DialogResult = DialogResult.Cancel };
            btnLogin.Click += BtnLogin_Click;
            AcceptButton = btnLogin;
            CancelButton = btnCancel;

            Controls.AddRange(new Control[]
            {
                new Label { Text = "Номын сангийн систем", Font = new Font("Segoe UI", 14, FontStyle.Bold),
                            ForeColor = Color.SteelBlue, AutoSize = true, Location = new Point(20, 15) },
                new Label { Text = "Хэрэглэгч:", Location = new Point(20, 63), AutoSize = true },
                new Label { Text = "Нууц үг:",   Location = new Point(20, 98), AutoSize = true },
                txtUser, txtPass, lblInfo, btnLogin, btnCancel
            });
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            if (txtUser.Text.Trim() == "admin" && txtPass.Text == "1234")
            {
                UserName = "admin";
                DialogResult = DialogResult.OK;   
            }
            else
            {
                lblInfo.Text = "Нэр эсвэл нууц үг буруу байна!";
                txtPass.Clear();
                txtPass.Focus();
            }
        }
    }
}