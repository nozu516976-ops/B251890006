using System;
using System.Windows.Forms;
using LibraryApp.Data;
using LibraryApp.Forms;

namespace LibraryApp
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            try
            {
                HereglegchiinSan.Beltgeh();
            }
            catch (Exception aldaa)
            {
                MessageBox.Show("SQL Server-тэй холбогдож чадсангүй.\n" +
                                "Data\\KhereglegchiinSan.cs доторх Server-ийн утгыг шалгана уу.\n\n" + aldaa.Message,
                                "Холболтын алдаа", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            DatasStore.Achaalakh();

            using (NevtrehForm nevtrekh = new NevtrehForm())
            {
                if (nevtrekh.ShowDialog() != DialogResult.OK)
                    return;

                Application.Run(new UndsenForm(nevtrekh.HereglegchNer));
            }
        }
    }
}
