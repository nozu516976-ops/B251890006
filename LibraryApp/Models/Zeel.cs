using System;
using System.ComponentModel;
using LibraryApp.Data;

namespace LibraryApp.Models
{
    public class Zeel
    {
        public int Kod { get; set; }

        [Browsable(false)]
        public int NomKod { get; set; }

        public string NomNer
        {
            get
            {
                Nom nom = DatasStore.NomOlokh(NomKod);
                return nom != null ? nom.Ner : "(устгагдсан ном)";
            }
        }

        public string UnshigchNer { get; set; }
        public string Utas { get; set; }
        public DateTime AvsanOgnoo { get; set; }
        public DateTime ButsaakhOgnoo { get; set; }
        public bool Butsaasan { get; set; }
        public DateTime? ButsaasanOgnoo { get; set; }

        [Browsable(false)]
        public bool KhugatsaaKhetersen
        {
            get { return !Butsaasan && DateTime.Today > ButsaakhOgnoo.Date; }
        }

        [Browsable(false)]
        public int KhetersenKhonog
        {
            get
            {
                DateTime tugsgul = Butsaasan && ButsaasanOgnoo.HasValue ? ButsaasanOgnoo.Value : DateTime.Today;
                int khonog = (tugsgul.Date - ButsaakhOgnoo.Date).Days;
                return khonog > 0 ? khonog : 0;
            }
        }
    }
}
