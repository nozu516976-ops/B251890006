using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using LibraryApp.Models;

namespace LibraryApp.Data
{
    public static class DatasStore
    {
        private const string OgnooFormat = "yyyy-MM-dd";
        private static readonly string Khavtas = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "data");
        private static string NomFail { get { return Path.Combine(Khavtas, "books.txt"); } }
        private static string ZeelFail { get { return Path.Combine(Khavtas, "loans.txt"); } }

        public static List<Nom> Nomuud = new List<Nom>();
        public static List<Zeel> Zeeluud = new List<Zeel>();

        public static void Achaalakh()
        {
            Nomuud.Clear();
            Zeeluud.Clear();
            try
            {
                if (!File.Exists(NomFail))
                {
                    JisheeOgogdol();
                    Khadgalakh();
                    return;
                }

                foreach (string mor in File.ReadAllLines(NomFail, Encoding.UTF8))
                {
                    string[] kh = mor.Split('|');
                    if (kh.Length < 7) continue;
                    Nomuud.Add(new Nom
                    {
                        Kod = int.Parse(kh[0]),
                        Ner = kh[1],
                        Zokhiogch = kh[2],
                        On = int.Parse(kh[3]),
                        Torol = kh[4],
                        NiitToo = int.Parse(kh[5]),
                        BaigaaToo = int.Parse(kh[6])
                    });
                }

                if (File.Exists(ZeelFail))
                {
                    foreach (string mor in File.ReadAllLines(ZeelFail, Encoding.UTF8))
                    {
                        string[] kh = mor.Split('|');
                        if (kh.Length < 8) continue;
                        Zeeluud.Add(new Zeel
                        {
                            Kod = int.Parse(kh[0]),
                            NomKod = int.Parse(kh[1]),
                            UnshigchNer = kh[2],
                            Utas = kh[3],
                            AvsanOgnoo = OgnooUnshikh(kh[4]),
                            ButsaakhOgnoo = OgnooUnshikh(kh[5]),
                            Butsaasan = kh[6] == "1",
                            ButsaasanOgnoo = kh[7] == "" ? (DateTime?)null : OgnooUnshikh(kh[7])
                        });
                    }
                }
            }
            catch (Exception aldaa)
            {
                MessageBox.Show("Өгөгдөл уншихад алдаа гарлаа:\n" + aldaa.Message, "Алдаа",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public static void Khadgalakh()
        {
            try
            {
                Directory.CreateDirectory(Khavtas);

                List<string> nomMoruud = Nomuud.Select(n => string.Join("|",
                    n.Kod, Tseverlekh(n.Ner), Tseverlekh(n.Zokhiogch), n.On, Tseverlekh(n.Torol), n.NiitToo, n.BaigaaToo)).ToList();
                File.WriteAllLines(NomFail, nomMoruud, Encoding.UTF8);

                List<string> zeelMoruud = Zeeluud.Select(z => string.Join("|",
                    z.Kod, z.NomKod, Tseverlekh(z.UnshigchNer), Tseverlekh(z.Utas),
                    z.AvsanOgnoo.ToString(OgnooFormat, CultureInfo.InvariantCulture),
                    z.ButsaakhOgnoo.ToString(OgnooFormat, CultureInfo.InvariantCulture),
                    z.Butsaasan ? "1" : "0",
                    z.ButsaasanOgnoo.HasValue ? z.ButsaasanOgnoo.Value.ToString(OgnooFormat, CultureInfo.InvariantCulture) : "")).ToList();
                File.WriteAllLines(ZeelFail, zeelMoruud, Encoding.UTF8);
            }
            catch (Exception aldaa)
            {
                MessageBox.Show("Хадгалахад алдаа гарлаа:\n" + aldaa.Message, "Алдаа",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public static int DaraagiinNomKod() { return Nomuud.Count == 0 ? 1 : Nomuud.Max(n => n.Kod) + 1; }
        public static int DaraagiinZeelKod() { return Zeeluud.Count == 0 ? 1 : Zeeluud.Max(z => z.Kod) + 1; }

        public static Nom NomOlokh(int kod) { return Nomuud.FirstOrDefault(n => n.Kod == kod); }

        private static DateTime OgnooUnshikh(string s)
        {
            return DateTime.ParseExact(s, OgnooFormat, CultureInfo.InvariantCulture);
        }

        private static string Tseverlekh(string s)
        {
            return (s ?? "").Replace("|", "/").Replace("\r", " ").Replace("\n", " ").Trim();
        }

        private static void JisheeOgogdol()
        {
            Nomuud.Add(new Nom { Kod = 1, Ner = "Тунгалаг Тамир", Zokhiogch = "Ч.Лодойдамба", On = 1962, Torol = "Уран зохиол", NiitToo = 3, BaigaaToo = 2 });
            Nomuud.Add(new Nom { Kod = 2, Ner = "Монголын нууц товчоо", Zokhiogch = "Тодорхойгүй", On = 1240, Torol = "Түүх", NiitToo = 5, BaigaaToo = 5 });
            Nomuud.Add(new Nom { Kod = 3, Ner = "C# програмчлалын үндэс", Zokhiogch = "Б.Бат", On = 2021, Torol = "Програмчлал", NiitToo = 2, BaigaaToo = 2 });
            Nomuud.Add(new Nom { Kod = 4, Ner = "Хүүхдийн үлгэрийн ном", Zokhiogch = "Д.Цэцэг", On = 2018, Torol = "Хүүхдийн", NiitToo = 4, BaigaaToo = 4 });
            Nomuud.Add(new Nom { Kod = 5, Ner = "Физикийн сонирхолтой баримтууд", Zokhiogch = "Я.Перельман", On = 1986, Torol = "Шинжлэх ухаан", NiitToo = 1, BaigaaToo = 1 });

            Zeeluud.Add(new Zeel
            {
                Kod = 1, NomKod = 1, UnshigchNer = "Болд", Utas = "99112233",
                AvsanOgnoo = DateTime.Today.AddDays(-20), ButsaakhOgnoo = DateTime.Today.AddDays(-6), Butsaasan = false
            });
        }
    }
}
