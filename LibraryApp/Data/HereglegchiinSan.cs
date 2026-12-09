using System;
using System.Security.Cryptography;
using Microsoft.Data.SqlClient;

namespace LibraryApp.Data
{
    public static class HereglegchiinSan
    {
        private const string Server = @"localhost";
        private const string BaaziinNer = "NomiinSanDB";

        private static string Masterholbolt
        {
            get { return "Server=" + Server + ";Database=master;Integrated Security=True;TrustServerCertificate=True;"; }
        }

        private static string Holbolt
        {
            get { return "Server=" + Server + ";Database=" + BaaziinNer + ";Integrated Security=True;TrustServerCertificate=True;"; }
        }

        public static void Beltgeh()
        {
            using (SqlConnection kholbolt = new SqlConnection(Masterholbolt))
            {
                kholbolt.Open();
                string sql = "IF DB_ID(N'" + BaaziinNer + "') IS NULL CREATE DATABASE [" + BaaziinNer + "];";
                using (SqlCommand komand = new SqlCommand(sql, kholbolt))
                {
                    komand.ExecuteNonQuery();
                }
            }

            using (SqlConnection kholbolt = new SqlConnection(Holbolt))
            {
                kholbolt.Open();
                string sql =
                    "IF OBJECT_ID(N'dbo.Khereglegch', N'U') IS NULL " +
                    "CREATE TABLE dbo.Khereglegch (" +
                    "  Kod INT IDENTITY(1,1) PRIMARY KEY," +
                    "  Ner NVARCHAR(50) NOT NULL UNIQUE," +
                    "  NuutsUgHash NVARCHAR(100) NOT NULL," +
                    "  Davs NVARCHAR(50) NOT NULL," +
                    "  BurtgesenOgnoo DATETIME NOT NULL DEFAULT GETDATE()" +
                    ");";
                using (SqlCommand komand = new SqlCommand(sql, kholbolt))
                {
                    komand.ExecuteNonQuery();
                }
            }

            if (!Baigaa("admin"))
                Burtgekh("admin", "1234");
        }

        public static bool Baigaa(string ner)
        {
            using (SqlConnection kholbolt = new SqlConnection(Holbolt))
            using (SqlCommand komand = new SqlCommand("SELECT COUNT(*) FROM dbo.Khereglegch WHERE Ner = @ner", kholbolt))
            {
                komand.Parameters.AddWithValue("@ner", ner);
                kholbolt.Open();
                return (int)komand.ExecuteScalar() > 0;
            }
        }

        public static void Burtgekh(string ner, string nuutsUg)
        {
            byte[] salt = RandomNumberGenerator.GetBytes(16);
            byte[] hash = HashGargah(nuutsUg, salt);

            using (SqlConnection kholbolt = new SqlConnection(Holbolt))
            using (SqlCommand komand = new SqlCommand(
                "INSERT INTO dbo.Khereglegch (Ner, NuutsUgHash, Davs) VALUES (@ner, @hash, @davs)", kholbolt))
            {
                komand.Parameters.AddWithValue("@ner", ner);
                komand.Parameters.AddWithValue("@hash", Convert.ToBase64String(hash));
                komand.Parameters.AddWithValue("@davs", Convert.ToBase64String(salt));
                kholbolt.Open();
                komand.ExecuteNonQuery();
            }
        }

        public static bool Nevtrekh(string ner, string nuutsUg)
        {
            using (SqlConnection kholbolt = new SqlConnection(Holbolt))
            using (SqlCommand komand = new SqlCommand(
                "SELECT NuutsUgHash, Davs FROM dbo.Khereglegch WHERE Ner = @ner", kholbolt))
            {
                komand.Parameters.AddWithValue("@ner", ner);
                kholbolt.Open();
                using (SqlDataReader unshigch = komand.ExecuteReader())
                {
                    if (!unshigch.Read())
                        return false;

                    byte[] khadgalsanHash = Convert.FromBase64String(unshigch.GetString(0));
                    byte[] davs = Convert.FromBase64String(unshigch.GetString(1));
                    byte[] oruulsanHash = HashGargah(nuutsUg, davs);
                    return CryptographicOperations.FixedTimeEquals(khadgalsanHash, oruulsanHash);
                }
            }
        }

        private static byte[] HashGargah(string nuutsUg, byte[] davs)
        {
            return Rfc2898DeriveBytes.Pbkdf2(nuutsUg, davs, 100000, HashAlgorithmName.SHA256, 32);
        }
    }
}