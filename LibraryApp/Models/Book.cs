using System.ComponentModel;

namespace LibraryApp.Models
{
    public class Book
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public int Year { get; set; }
        public string Genre { get; set; }
        public int Quantity { get; set; } 
        public int Available { get; set; }  

        [Browsable(false)]
        public string Display
        {
            get { return Title + " — " + Author + " (" + Available + " ш)"; }
        }
        public override string ToString()
        {
            return Display;
        }
    }
}
