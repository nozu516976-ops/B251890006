using System;
using System.Windows.Forms;
using LibraryApp.Data;
using LibraryApp.Models;

namespace LibraryApp.Forms
{
    public partial class NomForm : Form
    {
        public static readonly string[] Toroluud =
            { "Уран зохиол", "Шинжлэх ухаан", "Түүх", "Хүүхдийн", "Програмчлал", "Бусад" };

        private readonly Nom zasajBuiNom;
        public Nom UrDun { get; private set; }

        public NomForm() : this(null)
        {
        }

        public NomForm(Nom nom)
        {
            InitializeComponent();
            zasajBuiNom = nom;

            Text = nom == null ? "Шинэ ном нэмэх" : "Ном засах";

            numOn.Maximum = DateTime.Today.Year;
            numOn.Value = DateTime.Today.Year;
            cmbTorol.SelectedIndex = 0;

            if (zasajBuiNom != null)
            {
                txtNer.Text = zasajBuiNom.Ner;
                txtZokhiogch.Text = zasajBuiNom.Zokhiogch;
                numOn.Value = Math.Max(numOn.Minimum, Math.Min(numOn.Maximum, zasajBuiNom.On));
                int torolIndex = Array.IndexOf(Toroluud, zasajBuiNom.Torol);
                cmbTorol.SelectedIndex = torolIndex >= 0 ? torolIndex : Toroluud.Length - 1;

                int zeelsen = zasajBuiNom.NiitToo - zasajBuiNom.BaigaaToo;
                numToo.Minimum = Math.Max(1, zeelsen);
                numToo.Value = Math.Max(numToo.Minimum, zasajBuiNom.NiitToo);
            }
        }

        private void BtnKhadgalakh_Click(object sender, EventArgs e)
        {
            aldaaZaagch.Clear();
            string ner = txtNer.Text.Trim();
            string zokhiogch = txtZokhiogch.Text.Trim();

            int too = (int)numToo.Value;
            if (zasajBuiNom == null)
            {
                UrDun = new Nom { Kod = DatasStore.DaraagiinNomKod(), BaigaaToo = too };
            }
            else
            {
                int zeelsen = zasajBuiNom.NiitToo - zasajBuiNom.BaigaaToo;
                UrDun = zasajBuiNom;
                UrDun.BaigaaToo = too - zeelsen;
            }

            UrDun.Ner = ner;
            UrDun.Zokhiogch = zokhiogch;
            UrDun.On = (int)numOn.Value;
            UrDun.Torol = cmbTorol.SelectedItem.ToString();
            UrDun.NiitToo = too;

            DialogResult = DialogResult.OK;
            Close();
        }

        private void NomForm_Load(object sender, EventArgs e)
        {

        }
    }
}
