using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Chome8
{
    public class Library : IDisposable
    {
        private List<Book> books = new List<Book>();

        public Library()
        {
            Console.WriteLine("Бібліотека створена");
        }

        public void AddBook(Book book)
        {
            books.Add(book);
            Console.WriteLine($"Книга '{book.Title}' додана");
        }

        public void ShowBooks()
        {
            Console.WriteLine($"\nВсього книг: {books.Count}");
            foreach (var book in books)
            {
                book.DisplayInfo();
            }
        }

        public void Dispose()
        {
            Console.WriteLine("Dispose для бібліотеки");
            books.Clear();
            GC.SuppressFinalize(this);
        }

        ~Library()
        {
            Console.WriteLine("Фіналізатор для бібліотеки");
        }
    }
}
