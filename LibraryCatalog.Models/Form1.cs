using LibraryCatalog.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LibraryCatalog
{
    public partial class Form1 : Form
    {
        private List<Book> books;

        public Form1()
        {
            InitializeComponent();

            books = new List<Book>();

            books.Add(new Book());

            RefreshBookList();
        }

        private void RefreshBookList()
        {
            lstBooks.Items.Clear();

            foreach (Book book in books)
            {
                lstBooks.Items.Add(book);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string isbn = txtISBN.Text.Trim();
            string title = txtTitle.Text.Trim();
            string author = txtAuthor.Text.Trim();

            if (isbn == "" || title == "" || author == "")
            {
                MessageBox.Show("ISBN, Title, and Author are required.");
                return;
            }

            if (txtYear.Text.Trim() == "" &&
                txtCopies.Text.Trim() == "")
            {
                Book partialBook =
                    new Book(isbn, title, author);

                books.Add(partialBook);
            }
            else
            {
                int year;
                int copies;

                if (!int.TryParse(txtYear.Text, out year))
                {
                    MessageBox.Show("Invalid year.");
                    return;
                }

                if (!int.TryParse(txtCopies.Text, out copies))
                {
                    MessageBox.Show("Invalid copies.");
                    return;
                }

                Book fullBook =
                    new Book(isbn, title, author, year, copies);

                books.Add(fullBook);
            }

            RefreshBookList();
            ClearFields();
        }

        private void lstBooks_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstBooks.SelectedIndex >= 0)
            {
                Book selectedBook =
                    books[lstBooks.SelectedIndex];

                txtDetails.Text =
                    selectedBook.GetDetails();
            }
        }

        private void btnBorrow_Click(object sender, EventArgs e)
        {
            if (lstBooks.SelectedIndex >= 0)
            {
                Book selectedBook =
                    books[lstBooks.SelectedIndex];

                bool success =
                    selectedBook.BorrowCopy();

                if (!success)
                {
                    MessageBox.Show("No copies available.");
                }

                txtDetails.Text =
                    selectedBook.GetDetails();

                RefreshBookList();
            }
        }

        private void btnReturn_Click(object sender, EventArgs e)
        {
            if (lstBooks.SelectedIndex >= 0)
            {
                Book selectedBook =
                    books[lstBooks.SelectedIndex];

                selectedBook.ReturnCopy();

                txtDetails.Text =
                    selectedBook.GetDetails();

                RefreshBookList();
            }
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (lstBooks.SelectedIndex >= 0)
            {
                books.RemoveAt(lstBooks.SelectedIndex);

                RefreshBookList();

                txtDetails.Clear();
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void ClearFields()
        {
            txtISBN.Clear();
            txtTitle.Clear();
            txtAuthor.Clear();
            txtYear.Clear();
            txtCopies.Clear();

            txtISBN.Focus();
        }
    }
}