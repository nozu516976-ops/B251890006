using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using LibraryApp.Data;
using LibraryApp.Models;

namespace LibraryApp.Forms
{
    public class LoanForm : Form
    {
        private const int Torguuli = 500;   
        private readonly ComboBox cmbBook = new ComboBox();
        private readonly TextBox txtReader = new TextBox();
        private readonly TextBox txtPhone = new TextBox();
        private readonly DateTimePicker dtDue = new DateTimePicker();
        private readonly CheckBox chkActive = new CheckBox();
        private readonly DataGridView grid = new DataGridView();

        public LoanForm(int? bookId)
        {
            Text = "Зээлийн бүртгэл";
            Size = new Size(920, 580);
            MinimumSize = new Size(800, 450);
            StartPosition = FormStartPosition.CenterParent;
            Font = new Font("Segoe UI", 9.75f);

            GroupBox grp = new GroupBox { Text = "Шинээр зээлэх", Dock = DockStyle.Top, Height = 150 };

            grp.Controls.Add(new Label { Text = "Ном:", Location = new Point(15, 30), AutoSize = true });
            cmbBook.SetBounds(110, 27, 320, 25);
            cmbBook.DropDownStyle = ComboBoxStyle.DropDownList;

            grp.Controls.Add(new Label { Text = "Уншигч:", Location = new Point(15, 65), AutoSize = true });
            txtReader.SetBounds(110, 62, 320, 25);

            grp.Controls.Add(new Label { Text = "Утас:", Location = new Point(15, 100), AutoSize = true });
            txtPhone.SetBounds(110, 97, 150, 25);
            txtPhone.MaxLength = 8;
            txtPhone.KeyPress += (s, e) =>
            {
                if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar)) e.Handled = true;
            };

            grp.Controls.Add(new Label { Text = "Буцаах огноо:", Location = new Point(460, 30), AutoSize = true });
            dtDue.SetBounds(570, 27, 150, 25);
            dtDue.Format = DateTimePickerFormat.Custom;
            dtDue.CustomFormat = "yyyy-MM-dd";
            dtDue.MinDate = DateTime.Today.AddDays(1);
            dtDue.Value = DateTime.Today.AddDays(14);

            Button btnLend = new Button
            {
                Text = "Зээлдүүлэх",
                Location = new Point(570, 85),
                Size = new Size(150, 36),
                BackColor = Color.DarkOrange,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnLend.Click += BtnLend_Click;

            grp.Controls.AddRange(new Control[] { cmbBook, txtReader, txtPhone, dtDue, btnLend });

            Panel pnl = new Panel { Dock = DockStyle.Top, Height = 44 };
            chkActive.Text = "Зөвхөн буцаагаагүйг харуулах";
            chkActive.Location = new Point(12, 12);
            chkActive.AutoSize = true;
            chkActive.Checked = true;
            chkActive.CheckedChanged += (s, e) => RefreshLoans();

            Button btnReturn = new Button { Text = "Ном буцаан авах", Location = new Point(290, 6), Size = new Size(150, 32) };
            btnReturn.Click += BtnReturn_Click;

            Label legend = new Label
            {
                Text = "■ = хугацаа хэтэрсэн тул (хоногт " + Torguuli + "₮ торгууль)",
                ForeColor = Color.Firebrick,
                Location = new Point(460, 13),
                AutoSize = true
            };
            pnl.Controls.AddRange(new Control[] { chkActive, btnReturn, legend });

            grid.Dock = DockStyle.Fill;
            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.MultiSelect = false;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.RowHeadersVisible = false;
            grid.BackgroundColor = Color.White;
            grid.CellFormatting += Grid_CellFormatting;

            Controls.Add(grid);
            Controls.Add(pnl);
            Controls.Add(grp);

            LoadBooks(bookId);
            RefreshLoans();
        }

        private void LoadBooks(int? selectId)
        {
            List<Book> list = DataStore.Books.Where(b => b.Available > 0).OrderBy(b => b.Title).ToList();
            cmbBook.DataSource = null;
            cmbBook.DisplayMember = "Display";
            cmbBook.ValueMember = "Id";
            cmbBook.DataSource = list;

            if (selectId.HasValue && list.Any(b => b.Id == selectId.Value))
                cmbBook.SelectedValue = selectId.Value;
        }

        private void RefreshLoans()
        {
            List<Loan> list = DataStore.Loans
                .Where(l => !chkActive.Checked || !l.Returned)
                .OrderByDescending(l => l.LoanDate)
                .ToList();

            grid.DataSource = null;
            grid.DataSource = list;

            if (grid.Columns.Count > 0)
            {
                grid.Columns["Id"].HeaderText = "№";
                grid.Columns["Id"].FillWeight = 30;
                grid.Columns["BookTitle"].HeaderText = "Ном";
                grid.Columns["BookTitle"].FillWeight = 170;
                grid.Columns["ReaderName"].HeaderText = "Уншигч";
                grid.Columns["Phone"].HeaderText = "Утас";
                grid.Columns["LoanDate"].HeaderText = "Авсан";
                grid.Columns["LoanDate"].DefaultCellStyle.Format = "yyyy-MM-dd";
                grid.Columns["DueDate"].HeaderText = "Буцаах";
                grid.Columns["DueDate"].DefaultCellStyle.Format = "yyyy-MM-dd";
                grid.Columns["Returned"].HeaderText = "Буцаасан";
                grid.Columns["Returned"].FillWeight = 60;
                grid.Columns["ReturnDate"].HeaderText = "Буцаасан огноо";
                grid.Columns["ReturnDate"].DefaultCellStyle.Format = "yyyy-MM-dd";
            }
        }

        private void Grid_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;
            Loan l = grid.Rows[e.RowIndex].DataBoundItem as Loan;
            if (l == null) return;

            if (l.IsOverdue)
            {
                e.CellStyle.BackColor = Color.MistyRose;
                e.CellStyle.ForeColor = Color.Firebrick;
            }
            else if (l.Returned)
            {
                e.CellStyle.ForeColor = Color.Gray;
            }
        }

        private void BtnLend_Click(object sender, EventArgs e)
        {
            Book b = cmbBook.SelectedItem as Book;
            string reader = txtReader.Text.Trim();
            string phone = txtPhone.Text.Trim();

            if (b == null)
            {
                MessageBox.Show("Зээлдүүлэх боломжтой ном алга.", "Мэдээлэл", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (reader.Length < 2)
            {
                MessageBox.Show("Уншигчийн нэрийг оруулна уу.", "Анхааруулга", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtReader.Focus();
                return;
            }
            if (phone.Length != 8)
            {
                MessageBox.Show("Утасны дугаар 8 оронтой байх ёстой.", "Анхааруулга", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPhone.Focus();
                return;
            }

            if (DataStore.Loans.Any(l => l.IsOverdue && l.Phone == phone))
            {
                MessageBox.Show("Энэ уншигч хугацаа хэтэрсэн номтой тул шинээр зээлэх боломжгүй.", "Хязгаар",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Loan loan = new Loan
            {
                Id = DataStore.NextLoanId(),
                BookId = b.Id,
                ReaderName = reader,
                Phone = phone,
                LoanDate = DateTime.Today,
                DueDate = dtDue.Value.Date,
                Returned = false
            };
            DataStore.Loans.Add(loan);
            b.Available--;
            DataStore.Save();

            MessageBox.Show("\"" + b.Title + "\" номыг " + reader + "-д зээлдүүллээ.\nБуцаах огноо: " +
                loan.DueDate.ToString("yyyy-MM-dd"), "Амжилттай", MessageBoxButtons.OK, MessageBoxIcon.Information);

            txtReader.Clear();
            txtPhone.Clear();
            dtDue.Value = DateTime.Today.AddDays(14);
            LoadBooks(null);
            RefreshLoans();
        }

        private void BtnReturn_Click(object sender, EventArgs e)
        {
            Loan loan = grid.CurrentRow == null ? null : grid.CurrentRow.DataBoundItem as Loan;
            if (loan == null)
            {
                MessageBox.Show("Буцаах зээлээ хүснэгтээс сонгоно уу.", "Мэдээлэл", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (loan.Returned)
            {
                MessageBox.Show("Энэ ном аль хэдийн буцаагдсан байна.", "Мэдээлэл", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (MessageBox.Show("\"" + loan.BookTitle + "\" номыг буцаан авах уу?", "Баталгаажуулах",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            int days = loan.OverdueDays;

            loan.Returned = true;
            loan.ReturnDate = DateTime.Today;
            Book b = DataStore.FindBook(loan.BookId);
            if (b != null) b.Available++;
            DataStore.Save();

            if (days > 0)
            {
                MessageBox.Show("Хугацаа " + days + " хоног хэтэрсэн.\nТоргууль: " + (days * Torguuli).ToString("N0") + "₮",
                    "Торгууль", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                MessageBox.Show("Ном амжилттай буцаагдлаа.", "Амжилттай", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            LoadBooks(null);
            RefreshLoans();
        }
    }
}
