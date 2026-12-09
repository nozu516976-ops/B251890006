using System;
using System.ComponentModel;
using LibraryApp.Data;

namespace LibraryApp.Models
{
    public class Loan
    {
        public int Id { get; set; }

        [Browsable(false)]
        public int BookId { get; set; }

        public string BookTitle
        {
            get
            {
                Book b = DataStore.FindBook(BookId);
                return b != null ? b.Title : "(устгагдсан ном)";
            }
        }

        public string ReaderName { get; set; }
        public string Phone { get; set; }
        public DateTime LoanDate { get; set; }
        public DateTime DueDate { get; set; }
        public bool Returned { get; set; }
        public DateTime? ReturnDate { get; set; }

        [Browsable(false)]
        public bool IsOverdue
        {
            get { return !Returned && DateTime.Today > DueDate.Date; }
        }

        [Browsable(false)]
        public int OverdueDays
        {
            get
            {
                DateTime end = Returned && ReturnDate.HasValue ? ReturnDate.Value : DateTime.Today;
                int days = (end.Date - DueDate.Date).Days;
                return days > 0 ? days : 0;
            }
        }
    }
}
