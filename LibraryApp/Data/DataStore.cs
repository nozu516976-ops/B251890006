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
  
    public static class DataStore
    {
        private const string DateFmt = "yyyy-MM-dd";
        private static readonly string Folder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "data");
        private static string BooksFile { get { return Path.Combine(Folder, "books.txt"); } }
        private static string LoansFile { get { return Path.Combine(Folder, "loans.txt"); } }

        public static List<Book> Books = new List<Book>();
        public static List<Loan> Loans = new List<Loan>();

        public static void Load()
        {
            Books.Clear();
            Loans.Clear();
            try
            {
                if (!File.Exists(BooksFile))
                {
                    Seed();   
                    Save();
                    return;
                }

                foreach (string line in File.ReadAllLines(BooksFile, Encoding.UTF8))
                {
                    string[] p = line.Split('|');
                    if (p.Length < 7) continue;
                    Books.Add(new Book
                    {
                        Id = int.Parse(p[0]),
                        Title = p[1],
                        Author = p[2],
                        Year = int.Parse(p[3]),
                        Genre = p[4],
                        Quantity = int.Parse(p[5]),
                        Available = int.Parse(p[6])
                    });
                }

                if (File.Exists(LoansFile))
                {
                    foreach (string line in File.ReadAllLines(LoansFile, Encoding.UTF8))
                    {
                        string[] p = line.Split('|');
                        if (p.Length < 8) continue;
                        Loans.Add(new Loan
                        {
                            Id = int.Parse(p[0]),
                            BookId = int.Parse(p[1]),
                            ReaderName = p[2],
                            Phone = p[3],
                            LoanDate = ParseDate(p[4]),
                            DueDate = ParseDate(p[5]),
                            Returned = p[6] == "1",
                            ReturnDate = p[7] == "" ? (DateTime?)null : ParseDate(p[7])
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Өгөгдөл уншихад алдаа гарлаа:\n" + ex.Message, "Алдаа",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public static void Save()
        {
            try
            {
                Directory.CreateDirectory(Folder);

                List<string> bookLines = Books.Select(b => string.Join("|",
                    b.Id, Clean(b.Title), Clean(b.Author), b.Year, Clean(b.Genre), b.Quantity, b.Available)).ToList();
                File.WriteAllLines(BooksFile, bookLines, Encoding.UTF8);

                List<string> loanLines = Loans.Select(l => string.Join("|",
                    l.Id, l.BookId, Clean(l.ReaderName), Clean(l.Phone),
                    l.LoanDate.ToString(DateFmt, CultureInfo.InvariantCulture),
                    l.DueDate.ToString(DateFmt, CultureInfo.InvariantCulture),
                    l.Returned ? "1" : "0",
                    l.ReturnDate.HasValue ? l.ReturnDate.Value.ToString(DateFmt, CultureInfo.InvariantCulture) : "")).ToList();
                File.WriteAllLines(LoansFile, loanLines, Encoding.UTF8);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Хадгалахад алдаа гарлаа:\n" + ex.Message, "Алдаа",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public static int NextBookId() { return Books.Count == 0 ? 1 : Books.Max(b => b.Id) + 1; }
        public static int NextLoanId() { return Loans.Count == 0 ? 1 : Loans.Max(l => l.Id) + 1; }

        public static Book FindBook(int id) { return Books.FirstOrDefault(b => b.Id == id); }

        private static DateTime ParseDate(string s)
        {
            return DateTime.ParseExact(s, DateFmt, CultureInfo.InvariantCulture);
        }

        private static string Clean(string s)
        {
            return (s ?? "").Replace("|", "/").Replace("\r", " ").Replace("\n", " ").Trim();
        }

        private static void Seed()
        {
            Books.Add(new Book { Id = 1, Title = "Тунгалаг Тамир", Author = "Ч.Лодойдамба", Year = 1962, Genre = "Уран зохиол", Quantity = 3, Available = 2 });
            Books.Add(new Book { Id = 2, Title = "Монголын нууц товчоо", Author = "Тодорхойгүй", Year = 1240, Genre = "Түүх", Quantity = 5, Available = 5 });
            Books.Add(new Book { Id = 3, Title = "C# програмчлалын үндэс", Author = "Б.Бат", Year = 2021, Genre = "Програмчлал", Quantity = 2, Available = 2 });
            Books.Add(new Book { Id = 4, Title = "Хүүхдийн үлгэрийн ном", Author = "Д.Цэцэг", Year = 2018, Genre = "Хүүхдийн", Quantity = 4, Available = 4 });
            Books.Add(new Book { Id = 5, Title = "Физикийн сонирхолтой баримтууд", Author = "Я.Перельман", Year = 1986, Genre = "Шинжлэх ухаан", Quantity = 1, Available = 1 });

            Loans.Add(new Loan
            {
                Id = 1, BookId = 1, ReaderName = "Болд", Phone = "99112233",
                LoanDate = DateTime.Today.AddDays(-20), DueDate = DateTime.Today.AddDays(-6), Returned = false
            });
        }
    }
}
