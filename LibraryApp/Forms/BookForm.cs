using System;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using LibraryApp.Data;
using LibraryApp.Models;

namespace LibraryApp.Forms
{
    public class BookForm : Form
    {
        public static readonly string[] Genres =
            { "Уран зохиол", "Шинжлэх ухаан", "Түүх", "Хүүхдийн", "Програмчлал", "Бусад" };

        private readonly TextBox txtTitle = new TextBox();
        private readonly TextBox txtAuthor = new TextBox();
        private readonly NumericUpDown numYear = new NumericUpDown();
        private readonly ComboBox cmbGenre = new ComboBox();
        private readonly NumericUpDown numQty = new NumericUpDown();
        private readonly ErrorProvider err = new ErrorProvider();

        private readonly Book editing;   
        public Book Result { get; private set; }

        public BookForm(Book book)
        {
            editing = book;

            Text = book == null ? "Шинэ ном нэмэх" : "Ном засах";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(420, 290);
            Font = new Font("Segoe UI", 10);

            numYear.Minimum = 1000;
            numYear.Maximum = DateTime.Today.Year;
            numYear.Value = DateTime.Today.Year;

            cmbGenre.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbGenre.Items.AddRange(Genres);
            cmbGenre.SelectedIndex = 0;

            numQty.Minimum = 1;
            numQty.Maximum = 1000;
            numQty.Value = 1;

            int y = 20;
            AddRow("Номын нэр:", txtTitle, ref y);
            AddRow("Зохиогч:", txtAuthor, ref y);
            AddRow("Хэвлэсэн он:", numYear, ref y);
            AddRow("Төрөл:", cmbGenre, ref y);
            AddRow("Үлдэгдэл:", numQty, ref y);

            Button btnSave = new Button { Text = "Хадгалах", Location = new Point(160, y + 10), Size = new Size(110, 34) };
            Button btnCancel = new Button { Text = "Болих", Location = new Point(280, y + 10), Size = new Size(110, 34), DialogResult = DialogResult.Cancel };
            btnSave.Click += BtnSave_Click;
            Controls.Add(btnSave);
            Controls.Add(btnCancel);
            AcceptButton = btnSave;
            CancelButton = btnCancel;

          
            if (editing != null)
            {
                txtTitle.Text = editing.Title;
                txtAuthor.Text = editing.Author;
                numYear.Value = Math.Max(numYear.Minimum, Math.Min(numYear.Maximum, editing.Year));
                int gi = Array.IndexOf(Genres, editing.Genre);
                cmbGenre.SelectedIndex = gi >= 0 ? gi : Genres.Length - 1;

                int borrowed = editing.Quantity - editing.Available;
                numQty.Minimum = Math.Max(1, borrowed);
                numQty.Value = Math.Max(numQty.Minimum, editing.Quantity);
            }
        }

        private void AddRow(string label, Control c, ref int y)
        {
            Controls.Add(new Label { Text = label, Location = new Point(20, y + 3), AutoSize = true });
            c.Location = new Point(150, y);
            c.Width = 240;
            Controls.Add(c);
            y += 42;
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            err.Clear();
            string title = txtTitle.Text.Trim();
            string author = txtAuthor.Text.Trim();

            int qty = (int)numQty.Value;
            if (editing == null)
            {
                Result = new Book { Id = DataStore.NextBookId(), Available = qty };
            }
            else
            {
                int borrowed = editing.Quantity - editing.Available;
                Result = editing;
                Result.Available = qty - borrowed;
            }

            Result.Title = title;
            Result.Author = author;
            Result.Year = (int)numYear.Value;
            Result.Genre = cmbGenre.SelectedItem.ToString();
            Result.Quantity = qty;

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
