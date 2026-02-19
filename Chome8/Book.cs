using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Chome8
{
    public class Book : IDisposable
    {
        public string Title { get; set; }
        public string Author { get; set; }
        public int Year { get; set; }
        public int Pages { get; set; }

        public Book(string title, string author, int year, int pages)
        {
            Title = title;
            Author = author;
            Year = year;
            Pages = pages;
            Console.WriteLine($"Книга '{Title}' створена");
        }

        public void DisplayInfo()
        {
            Console.WriteLine($"Назва: {Title}");
            Console.WriteLine($"Автор: {Author}");
            Console.WriteLine($"Рік: {Year}");
            Console.WriteLine($"Сторінок: {Pages}");
            Console.WriteLine();
        }

        ~Book()
        {
            Console.WriteLine($"Фіналізатор для книги '{Title}'");
        }

        public void Dispose()
        {
            Console.WriteLine($"Dispose для книги '{Title}'");
            GC.SuppressFinalize(this);
        }
    }
}
