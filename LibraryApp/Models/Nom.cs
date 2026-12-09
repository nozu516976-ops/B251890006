using System.ComponentModel;

namespace LibraryApp.Models
{
    public class Nom
    {
        public int Kod { get; set; }
        public string Ner { get; set; }
        public string Zokhiogch { get; set; }
        public int On { get; set; }
        public string Torol { get; set; }
        public int NiitToo { get; set; }
        public int BaigaaToo { get; set; }

        [Browsable(false)]
        public string Kharuulakh
        {
            get { return Ner + " — " + Zokhiogch + " (" + BaigaaToo + " ш)"; }
        }

        public override string ToString()
        {
            return Kharuulakh;
        }
    }
}
