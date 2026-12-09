using System;
using System.Drawing;
using System.Windows.Forms;
using LibraryApp.Data;

namespace LibraryApp.Forms
{
    public partial class NevtrehForm : Form
    {


        public string HereglegchNer { get; private set; }

        public NevtrehForm()
        {
            InitializeComponent();
        }

        private void BtnNevtrekh_Click(object sender, EventArgs e)
        {
            string ner = txtKhereglegch.Text.Trim();
            string nuutsUg = txtNuutsUg.Text;

            if (ner == "" || nuutsUg == "")
            {
                MedeeKharuulah("Нэр, нууц үгээ оруулна уу!", Color.Red);
                return;
            }

            bool zov;
            try
            {
                zov = HereglegchiinSan.Nevtrekh(ner, nuutsUg);
            }
            catch (Exception aldaa)
            {
                MessageBox.Show("SQL Server-тэй холбогдоход алдаа гарлаа:\n" + aldaa.Message, "Алдаа",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (zov)
            {
                HereglegchNer = ner;
                DialogResult = DialogResult.OK;
                return;
            }

        }

        private void BtnBurtguulekh_Click(object sender, EventArgs e)
        {
            using (BurtgelForm f = new BurtgelForm())
            {
                if (f.ShowDialog(this) == DialogResult.OK)
                {
                    txtKhereglegch.Text = f.ShineNer;
                    txtNuutsUg.Clear();
                    txtNuutsUg.Focus();
                    MedeeKharuulah("Бүртгэл амжилттай үүслээ. Нэвтэрнэ үү.", Color.SeaGreen);
                }
            }
        }

        private void MedeeKharuulah(string medee, Color ongo)
        {
            lblMedeelel.ForeColor = ongo;
            lblMedeelel.Text = medee;
        }

        private void NevtrehForm_Load(object sender, EventArgs e)
        {

        }
    }
}
