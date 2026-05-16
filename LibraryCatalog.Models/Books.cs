using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace LibraryCatalog.Models
{
    public class Book
    {
        private string _isbn;
        private string _title;
        private string _author;
        private int _year;
        private int _copies;

        public string ISBN
        {
            get { return _isbn; }
            set { _isbn = value; }
        }

        public string Title
        {
            get { return _title; }
            set { _title = value; }
        }

        public string Author
        {
            get { return _author; }
            set { _author = value; }
        }

        public int Year
        {
            get { return _year; }
            set
            {
                int currentYear = DateTime.Now.Year;

                if (value < 1450 || value > currentYear)
                    _year = 1450;
                else
                    _year = value;
            }
        }

        public int Copies
        {
            get { return _copies; }
            set
            {
                if (value < 0)
                    _copies = 0;
                else
                    _copies = value;
            }
        }

        public Book()
        {
            ISBN = "000-0000000000";
            Title = "Untitled";
            Author = "Unknown";
            Year = 1450;
            Copies = 0;
        }

        public Book(string isbn, string title, string author)
        {
            ISBN = isbn;
            Title = title;
            Author = author;
            Year = 1450;
            Copies = 0;
        }

        public Book(string isbn, string title, string author, int year, int copies)
        {
            ISBN = isbn;
            Title = title;
            Author = author;
            Year = year;
            Copies = copies;
        }

        public string GetDetails()
        {
            return
                "ISBN: " + ISBN + Environment.NewLine +
                "Title: " + Title + Environment.NewLine +
                "Author: " + Author + Environment.NewLine +
                "Year Published: " + Year + Environment.NewLine +
                "Copies Available: " + Copies;
        }

        public bool BorrowCopy()
        {
            if (Copies > 0)
            {
                Copies--;
                return true;
            }

            return false;
        }

        public bool ReturnCopy()
        {
            Copies++;
            return true;
        }

        public override string ToString()
        {
            return Title + " — " + ISBN;
        }
    }
}