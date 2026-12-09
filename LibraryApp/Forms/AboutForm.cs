using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace LibraryApp.Forms
{
    public class AboutForm : Form
    {
        public AboutForm()
        {
            Text = "Мэдээлэл";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(400, 250);
            Font = new Font("Segoe UI", 10);

            Label title = new Label
            {
                Text = "Номын сангийн бүртгэлийн систем",
                Font = new Font("Segoe UI", 13, FontStyle.Bold),
                ForeColor = Color.SteelBlue,
                AutoSize = true,
                Location = new Point(20, 20)
            };

            Label info = new Label
            {
                Text = "Хувилбар: 1.0\n" +
                       "Хэл: C#, Windows Forms\n\n" +
                       "Боловсруулсан: [GNominzul",
                AutoSize = true,
                Location = new Point(22, 60)
            };

            Button ok = new Button { Text = "Хаах", Location = new Point(280, 200), Size = new Size(100, 32), DialogResult = DialogResult.OK };
            AcceptButton = ok;
            CancelButton = ok;

            Controls.AddRange(new Control[] { title, info, ok });
        }
    }
}
