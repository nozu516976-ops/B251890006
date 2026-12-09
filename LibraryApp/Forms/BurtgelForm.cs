using System;
using System.Windows.Forms;
using LibraryApp.Data;

namespace LibraryApp.Forms
{
    public partial class BurtgelForm : Form
    {
        public string ShineNer { get; private set; }

        public BurtgelForm()
        {
            InitializeComponent();
        }

        private void BtnBurtgeh_Click(object sender, EventArgs e)
        {
            aldaaZaagch.Clear();
            string ner = txtNer.Text.Trim();
            string nuutsUg = txtNuutsUg.Text;
            bool zov = true;

            if (ner.Length < 3)
            {
                aldaaZaagch.SetError(txtNer, "Нэр хамгийн багадаа 3 тэмдэгт байна.");
                zov = false;
            }
            if (nuutsUg.Length < 4)
            {
                aldaaZaagch.SetError(txtNuutsUg, "Нууц үг хамгийн багадаа 4 тэмдэгт байна.");
                zov = false;
            }
            if (nuutsUg != txtNuutsUgDavtakh.Text)
            {
                aldaaZaagch.SetError(txtNuutsUgDavtakh, "Нууц үг таарахгүй байна.");
                zov = false;
            }
            if (!zov) return;

            try
            {
                if (HereglegchiinSan.Baigaa(ner))
                {
                    aldaaZaagch.SetError(txtNer, "Ийм нэртэй хэрэглэгч бүртгэлтэй байна.");
                    txtNer.Focus();
                    return;
                }

                HereglegchiinSan.Burtgekh(ner, nuutsUg);
            }
            catch (Exception aldaa)
            {
                MessageBox.Show("Бүртгэл хадгалахад алдаа гарлаа:\n" + aldaa.Message, "Алдаа",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            ShineNer = ner;
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
