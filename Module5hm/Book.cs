using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Module5hm
{
    public class Book
    {
        public string Title { get; set; }
        public string Author { get; set; }
        public int Year { get; set; }
        public string Genre { get; set; }

        public Book(string title, string author, int year, string genre)
        {
            Title = title;
            Author = author;
            Year = year;
            Genre = genre;
        }

        public override string ToString()
        {
            return $"'{Title}' - {Author} ({Year}) [{Genre}]";
        }
    }
    public class ReadingList
    {
        private List<Book> books;

        public ReadingList()
        {
            books = new List<Book>();
        }

        public Book this[int index]
        {
            get
            {
                if (index >= 0 && index < books.Count)
                    return books[index];
                throw new IndexOutOfRangeException("Book with this index doesn't exist");
            }
            set
            {
                if (index >= 0 && index < books.Count)
                    books[index] = value;
                else
                    throw new IndexOutOfRangeException("Book with this index doesn't exist");
            }
        }

        public int Count => books.Count;

        public void AddBook(Book book)
        {
            books.Add(book);
        }

        public bool RemoveBook(Book book)
        {
            return books.Remove(book);
        }

        public bool Contains(Book book)
        {
            return books.Contains(book);
        }

        public static ReadingList operator +(ReadingList list, Book book)
        {
            list.AddBook(book);
            return list;
        }

        public static ReadingList operator -(ReadingList list, Book book)
        {
            list.RemoveBook(book);
            return list;
        }
        public void DisplayBooks()
        {
            if (books.Count == 0)
            {
                Console.WriteLine("Reading list is empty");
                return;
            }

            Console.WriteLine("Reading List:");
            for (int i = 0; i < books.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {books[i]}");
            }
        }
    }
}
