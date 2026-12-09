using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using LibraryApp.Data;
using LibraryApp.Models;

namespace LibraryApp.Forms
{
    public class MainForm : Form
    {
        private DataGridView grid = new DataGridView();
        private TextBox txtSearch = new TextBox();
        private ComboBox cmbFilter = new ComboBox();
        private ToolStripStatusLabel lblStatus = new ToolStripStatusLabel();

        public MainForm(string user)
        {
            Text = "Номын сангийн бүртгэлийн систем";
            Size = new Size(980, 620);
            StartPosition = FormStartPosition.CenterScreen;
            Font = new Font("Segoe UI", 10);

        
            MenuStrip menu = new MenuStrip();

            ToolStripMenuItem mFile = new ToolStripMenuItem("Файл");
            mFile.DropDownItems.Add("Хадгалах", null, MenuSave_Click);
            mFile.DropDownItems.Add("Гарах", null, MenuExit_Click);

            ToolStripMenuItem mBook = new ToolStripMenuItem("Ном");
            mBook.DropDownItems.Add("Нэмэх", null, BtnAdd_Click);
            mBook.DropDownItems.Add("Засах", null, BtnEdit_Click);
            mBook.DropDownItems.Add("Устгах", null, BtnDelete_Click);

            ToolStripMenuItem mLoan = new ToolStripMenuItem("Зээл");
            mLoan.DropDownItems.Add("Зээлийн бүртгэл", null, BtnLoans_Click);

            ToolStripMenuItem mHelp = new ToolStripMenuItem("Тусламж");
            mHelp.DropDownItems.Add("Мэдээлэл", null, MenuAbout_Click);

            menu.Items.Add(mFile);
            menu.Items.Add(mBook);
            menu.Items.Add(mLoan);
            menu.Items.Add(mHelp);

            Panel top = new Panel();
            top.Dock = DockStyle.Top;
            top.Height = 48;

            Label lblSearch = new Label();
            lblSearch.Text = "Хайх:";
            lblSearch.Location = new Point(12, 15);
            lblSearch.AutoSize = true;

            txtSearch.Location = new Point(65, 12);
            txtSearch.Width = 250;
            txtSearch.TextChanged += Filter_Changed;

            Label lblGenre = new Label();
            lblGenre.Text = "Төрөл:";
            lblGenre.Location = new Point(335, 15);
            lblGenre.AutoSize = true;

            cmbFilter.Location = new Point(395, 12);
            cmbFilter.Width = 180;
            cmbFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFilter.Items.Add("Бүгд");
            cmbFilter.Items.AddRange(BookForm.Genres);
            cmbFilter.SelectedIndex = 0;
            cmbFilter.SelectedIndexChanged += Filter_Changed;

            top.Controls.Add(lblSearch);
            top.Controls.Add(txtSearch);
            top.Controls.Add(lblGenre);
            top.Controls.Add(cmbFilter);

            FlowLayoutPanel bottom = new FlowLayoutPanel();
            bottom.Dock = DockStyle.Bottom;
            bottom.Height = 52;
            bottom.Padding = new Padding(8);

            bottom.Controls.Add(MakeButton("Нэмэх", Color.SeaGreen, BtnAdd_Click));
            bottom.Controls.Add(MakeButton("Засах", Color.SteelBlue, BtnEdit_Click));
            bottom.Controls.Add(MakeButton("Устгах", Color.IndianRed, BtnDelete_Click));
            bottom.Controls.Add(MakeButton("Зээлдүүлэх", Color.DarkOrange, BtnLend_Click));
            bottom.Controls.Add(MakeButton("Зээлийн бүртгэл", Color.SlateGray, BtnLoans_Click));

            grid.Dock = DockStyle.Fill;
            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.MultiSelect = false;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.RowHeadersVisible = false;
            grid.BackgroundColor = Color.White;
            grid.CellDoubleClick += BtnEdit_Click;

            StatusStrip status = new StatusStrip();
            lblStatus.Spring = true;
            lblStatus.TextAlign = ContentAlignment.MiddleLeft;
            status.Items.Add(lblStatus);
            status.Items.Add("Хэрэглэгч: " + user);

            Controls.Add(grid);
            Controls.Add(top);
            Controls.Add(bottom);
            Controls.Add(status);
            Controls.Add(menu);

            FormClosing += MainForm_FormClosing;

            RefreshGrid();
        }

        private Button MakeButton(string text, Color color, EventHandler click)
        {
            Button b = new Button();
            b.Text = text;
            b.Size = new Size(140, 34);
            b.BackColor = color;
            b.ForeColor = Color.White;
            b.FlatStyle = FlatStyle.Flat;
            b.Click += click;
            return b;
        }

        private void RefreshGrid()
        {
            string q = txtSearch.Text.Trim().ToLower();
            string genre = cmbFilter.Text;

            List<Book> list = new List<Book>();
            foreach (Book b in DataStore.Books)
            {
                bool textOk = q == "" || b.Title.ToLower().Contains(q) || b.Author.ToLower().Contains(q);
                bool genreOk = genre == "Бүгд" || b.Genre == genre;

                if (textOk && genreOk)
                    list.Add(b);
            }

            grid.DataSource = null;
            grid.DataSource = list;

            if (grid.Columns.Count > 0)
            {
                grid.Columns["Kod"].HeaderText = "№";
                grid.Columns["Title"].HeaderText = "Номын нэр";
                grid.Columns["Author"].HeaderText = "Зохиогч";
                grid.Columns["Year"].HeaderText = "Он";
                grid.Columns["Genre"].HeaderText = "Төрөл";
                grid.Columns["Quantity"].HeaderText = "Нийт";
                grid.Columns["Available"].HeaderText = "Байгаа";
            }

            int active = 0;
            int overdue = 0;
            foreach (Loan l in DataStore.Loans)
            {
                if (!l.Returned) active++;
                if (l.IsOverdue) overdue++;
            }

            lblStatus.Text = "Нийт ном: " + DataStore.Books.Count +
                             "  |  Харагдаж буй: " + list.Count +
                             "  |  Зээлд байгаа: " + active +
                             "  |  Хугацаа хэтэрсэн: " + overdue;
        }

        private Book SelectedBook()
        {
            if (grid.CurrentRow == null)
                return null;
            return (Book)grid.CurrentRow.DataBoundItem;
        }

        private void Filter_Changed(object sender, EventArgs e)
        {
            RefreshGrid();
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            BookForm f = new BookForm(null);
            if (f.ShowDialog() == DialogResult.OK)
            {
                DataStore.Books.Add(f.Result);
                DataStore.Save();
                RefreshGrid();
            }
        }

        private void BtnEdit_Click(object sender, EventArgs e)
        {
            Book b = SelectedBook();
            if (b == null)
            {
                MessageBox.Show("Засах номоо сонгоно уу.");
                return;
            }

            BookForm f = new BookForm(b);
            if (f.ShowDialog() == DialogResult.OK)
            {
                DataStore.Save();
                RefreshGrid();
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            Book b = SelectedBook();
            if (b == null)
            {
                MessageBox.Show("Устгах номоо сонгоно уу.");
                return;
            }
        }

        private void BtnLend_Click(object sender, EventArgs e)
        {
            Book b = SelectedBook();
            LoanForm f;
            if (b == null)
                f = new LoanForm(null);
            else
                f = new LoanForm(b.Id);

            f.ShowDialog();
            RefreshGrid();
        }

        private void BtnLoans_Click(object sender, EventArgs e)
        {
            LoanForm f = new LoanForm(null);
            f.ShowDialog();
            RefreshGrid();
        }

        private void MenuSave_Click(object sender, EventArgs e)
        {
            DataStore.Save();
            MessageBox.Show("Хадгалагдлаа.");
        }

        private void MenuExit_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void MenuAbout_Click(object sender, EventArgs e)
        {
            AboutForm f = new AboutForm();
            f.ShowDialog();
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            DataStore.Save();
        }
    }
}
