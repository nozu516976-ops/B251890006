using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using LibraryApp.Data;
using LibraryApp.Models;

namespace LibraryApp.Forms
{
    public partial class ZeelForm : Form
    {
        private const int Torguuli = 500;

        public ZeelForm() : this(null)
        {
        }

        public ZeelForm(int? nomKod)
        {
            InitializeComponent();

            dtButsaakh.MinDate = DateTime.Today.AddDays(1);
            dtButsaakh.Value = DateTime.Today.AddDays(14);
            lblTailbar.Text = "■ = хугацаа хэтэрсэн тул (хоногт " + Torguuli + "₮ торгууль)";

            NomuudAchaalakh(nomKod);
            ZeeluudShinechlekh();
        }

        private void TxtUtas_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar)) e.Handled = true;
        }

        private void ChkIdevkhtei_CheckedChanged(object sender, EventArgs e)
        {
            ZeeluudShinechlekh();
        }

        private void NomuudAchaalakh(int? songokhKod)
        {
            List<Nom> jagsaalt = DatasStore.Nomuud.Where(n => n.BaigaaToo > 0).OrderBy(n => n.Ner).ToList();
            cmbNom.DataSource = null;
            cmbNom.DisplayMember = "Kharuulakh";
            cmbNom.ValueMember = "Kod";
            cmbNom.DataSource = jagsaalt;

            if (songokhKod.HasValue && jagsaalt.Any(n => n.Kod == songokhKod.Value))
                cmbNom.SelectedValue = songokhKod.Value;
        }

        private void ZeeluudShinechlekh()
        {
            List<Zeel> jagsaalt = DatasStore.Zeeluud
                .Where(z => !chkIdevkhtei.Checked || !z.Butsaasan)
                .OrderByDescending(z => z.AvsanOgnoo)
                .ToList();

            khusnegt.DataSource = null;
            khusnegt.DataSource = jagsaalt;

            if (khusnegt.Columns.Count > 0)
            {
                khusnegt.Columns["Kod"].HeaderText = "№";
                khusnegt.Columns["Kod"].FillWeight = 30;
                khusnegt.Columns["NomNer"].HeaderText = "Ном";
                khusnegt.Columns["NomNer"].FillWeight = 170;
                khusnegt.Columns["UnshigchNer"].HeaderText = "Уншигч";
                khusnegt.Columns["Utas"].HeaderText = "Утас";
                khusnegt.Columns["AvsanOgnoo"].HeaderText = "Авсан";
                khusnegt.Columns["AvsanOgnoo"].DefaultCellStyle.Format = "yyyy-MM-dd";
                khusnegt.Columns["ButsaakhOgnoo"].HeaderText = "Буцаах";
                khusnegt.Columns["ButsaakhOgnoo"].DefaultCellStyle.Format = "yyyy-MM-dd";
                khusnegt.Columns["Butsaasan"].HeaderText = "Буцаасан";
                khusnegt.Columns["Butsaasan"].FillWeight = 60;
                khusnegt.Columns["ButsaasanOgnoo"].HeaderText = "Буцаасан огноо";
                khusnegt.Columns["ButsaasanOgnoo"].DefaultCellStyle.Format = "yyyy-MM-dd";
            }
        }

        private void Khusnegt_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;
            Zeel zeel = khusnegt.Rows[e.RowIndex].DataBoundItem as Zeel;
            if (zeel == null) return;

            if (zeel.KhugatsaaKhetersen)
            {
                e.CellStyle.BackColor = Color.MistyRose;
                e.CellStyle.ForeColor = Color.Firebrick;
            }
            else if (zeel.Butsaasan)
            {
                e.CellStyle.ForeColor = Color.Gray;
            }
        }

        private void BtnZeelduulekh_Click(object sender, EventArgs e)
        {
            Nom nom = cmbNom.SelectedItem as Nom;
            string unshigch = txtUnshigch.Text.Trim();
            string utas = txtUtas.Text.Trim();

            if (nom == null)
            {
                MessageBox.Show("Зээлдүүлэх боломжтой ном алга.", "Мэдээлэл", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (unshigch.Length < 2)
            {
                MessageBox.Show("Уншигчийн нэрийг оруулна уу.", "Анхааруулга", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUnshigch.Focus();
                return;
            }
            if (utas.Length != 8)
            {
                MessageBox.Show("Утасны дугаар 8 оронтой байх ёстой.", "Анхааруулга", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUtas.Focus();
                return;
            }

            if (DatasStore.Zeeluud.Any(z => z.KhugatsaaKhetersen && z.Utas == utas))
            {
                MessageBox.Show("Энэ уншигч хугацаа хэтэрсэн номтой тул шинээр зээлэх боломжгүй.", "Хязгаар",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Zeel zeel = new Zeel
            {
                Kod = DatasStore.DaraagiinZeelKod(),
                NomKod = nom.Kod,
                UnshigchNer = unshigch,
                Utas = utas,
                AvsanOgnoo = DateTime.Today,
                ButsaakhOgnoo = dtButsaakh.Value.Date,
                Butsaasan = false
            };
            DatasStore.Zeeluud.Add(zeel);
            nom.BaigaaToo--;
            DatasStore.Khadgalakh();

            MessageBox.Show("\"" + nom.Ner + "\" номыг " + unshigch + "-д зээлдүүллээ.\nБуцаах огноо: " +
                zeel.ButsaakhOgnoo.ToString("yyyy-MM-dd"), "Амжилттай", MessageBoxButtons.OK, MessageBoxIcon.Information);

            txtUnshigch.Clear();
            txtUtas.Clear();
            dtButsaakh.Value = DateTime.Today.AddDays(14);
            NomuudAchaalakh(null);
            ZeeluudShinechlekh();
        }

        private void BtnButsaanAvakh_Click(object sender, EventArgs e)
        {
            Zeel zeel = khusnegt.CurrentRow == null ? null : khusnegt.CurrentRow.DataBoundItem as Zeel;
            if (zeel == null)
            {
                MessageBox.Show("Буцаах зээлээ хүснэгтээс сонгоно уу.", "Мэдээлэл", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (zeel.Butsaasan)
            {
                MessageBox.Show("Энэ ном аль хэдийн буцаагдсан байна.", "Мэдээлэл", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (MessageBox.Show("\"" + zeel.NomNer + "\" номыг буцаан авах уу?", "Баталгаажуулах",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            int khonog = zeel.KhetersenKhonog;

            zeel.Butsaasan = true;
            zeel.ButsaasanOgnoo = DateTime.Today;
            Nom nom = DatasStore.NomOlokh(zeel.NomKod);
            if (nom != null) nom.BaigaaToo++;
            DatasStore.Khadgalakh();

            if (khonog > 0)
            {
                MessageBox.Show("Хугацаа " + khonog + " хоног хэтэрсэн.\nТоргууль: " + (khonog * Torguuli).ToString("N0") + "₮",
                    "Торгууль", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                MessageBox.Show("Ном амжилттай буцаагдлаа.", "Амжилттай", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            NomuudAchaalakh(null);
            ZeeluudShinechlekh();
        }
    }
}
