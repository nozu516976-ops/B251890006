using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using LibraryApp.Data;
using LibraryApp.Models;

namespace LibraryApp.Forms
{
    public partial class UndsenForm : Form
    {
        public UndsenForm() : this("")
        {
        }

        public UndsenForm(string khereglegch)
        {
            InitializeComponent();

            cmbShuukh.SelectedIndex = 0;
            lblKhereglegch.Text = "Хэрэглэгч: " + khereglegch;

            KhusnegtShinechlekh();
        }

        private void Khusnegt_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
                BtnZasakh_Click(sender, e);
        }

        private void KhusnegtShinechlekh()
        {
            string khaikhUg = txtKhaikh.Text.Trim().ToLower();
            string torol = cmbShuukh.Text;

            List<Nom> jagsaalt = new List<Nom>();
            foreach (Nom nom in DatasStore.Nomuud)
            {
                bool bichverTaarsan = khaikhUg == "" || nom.Ner.ToLower().Contains(khaikhUg) || nom.Zokhiogch.ToLower().Contains(khaikhUg);
                bool torolTaarsan = torol == "Бүгд" || nom.Torol == torol;

                if (bichverTaarsan && torolTaarsan)
                    jagsaalt.Add(nom);
            }

            khusnegt.DataSource = null;
            khusnegt.DataSource = jagsaalt;

            if (khusnegt.Columns.Count > 0)
            {
                khusnegt.Columns["Kod"].HeaderText = "№";
                khusnegt.Columns["Ner"].HeaderText = "Номын нэр";
                khusnegt.Columns["Zokhiogch"].HeaderText = "Зохиогч";
                khusnegt.Columns["On"].HeaderText = "Он";
                khusnegt.Columns["Torol"].HeaderText = "Төрөл";
                khusnegt.Columns["NiitToo"].HeaderText = "Нийт";
                khusnegt.Columns["BaigaaToo"].HeaderText = "Байгаа";
            }

            int zeeldBaigaa = 0;
            int khetersen = 0;
            foreach (Zeel zeel in DatasStore.Zeeluud)
            {
                if (!zeel.Butsaasan) zeeldBaigaa++;
                if (zeel.KhugatsaaKhetersen) khetersen++;
            }

            lblTolov.Text = "Нийт ном: " + DatasStore.Nomuud.Count +
                            "  |  Харагдаж буй: " + jagsaalt.Count +
                            "  |  Зээлд байгаа: " + zeeldBaigaa +
                            "  |  Хугацаа хэтэрсэн: " + khetersen;
        }

        private Nom SongosonNom()
        {
            if (khusnegt.CurrentRow == null)
                return null;
            return (Nom)khusnegt.CurrentRow.DataBoundItem;
        }

        private void Shuult_Oorchlogdson(object sender, EventArgs e)
        {
            KhusnegtShinechlekh();
        }

        private void BtnNemekh_Click(object sender, EventArgs e)
        {
            NomForm f = new NomForm(null);
            if (f.ShowDialog() == DialogResult.OK)
            {
                DatasStore.Nomuud.Add(f.UrDun);
                DatasStore.Khadgalakh();
                KhusnegtShinechlekh();
            }
        }

        private void BtnZasakh_Click(object sender, EventArgs e)
        {
            Nom nom = SongosonNom();
            if (nom == null)
            {
                MessageBox.Show("Засах номоо сонгоно уу.");
                return;
            }

            NomForm f = new NomForm(nom);
            if (f.ShowDialog() == DialogResult.OK)
            {
                DatasStore.Khadgalakh();
                KhusnegtShinechlekh();
            }
        }

        private void BtnUstgakh_Click(object sender, EventArgs e)
        {
            Nom nom = SongosonNom();
            if (nom == null)
            {
                MessageBox.Show("Устгах номоо сонгоно уу.");
                return;
            }
        }

        private void BtnZeelduulekh_Click(object sender, EventArgs e)
        {
            Nom nom = SongosonNom();
            ZeelForm f;
            if (nom == null)
                f = new ZeelForm(null);
            else
                f = new ZeelForm(nom.Kod);

            f.ShowDialog();
            KhusnegtShinechlekh();
        }

        private void BtnZeeliinBurtgel_Click(object sender, EventArgs e)
        {
            ZeelForm f = new ZeelForm(null);
            f.ShowDialog();
            KhusnegtShinechlekh();
        }

        private void TsesKhadgalakh_Click(object sender, EventArgs e)
        {
            DatasStore.Khadgalakh();
            MessageBox.Show("Хадгалагдлаа.");
        }

        private void TsesGarakh_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void TsesMedeelel_Click(object sender, EventArgs e)
        {
            MedeelelForm f = new MedeelelForm();
            f.ShowDialog();
        }

        private void UndsenForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            DatasStore.Khadgalakh();
        }
    }
}
