namespace Chome8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("ТЕСТ 1: КНИГА\n");

            Book b1 = new Book("Кобзар", "Шевченко", 1840, 300);
            b1.DisplayInfo();
            b1.Dispose();

            using (Book b2 = new Book("Лісова пісня", "Леся Українка", 1911, 150))
            {
                b2.DisplayInfo();
            }

            Book b3 = new Book("Тіні забутих предків", "Коцюбинський", 1911, 200);
            b3.DisplayInfo();
            b3 = null;

            Console.WriteLine("\nТЕСТ 2: БІБЛІОТЕКА\n");

            using (Library lib = new Library())
            {
                lib.AddBook(new Book("Майстер і Маргарита", "Булгаков", 1967, 480));
                lib.AddBook(new Book("1984", "Орвелл", 1949, 328));
                lib.ShowBooks();
            }

            Console.WriteLine("\nВиклик GC...");
            GC.Collect();
            GC.WaitForPendingFinalizers();

            Console.WriteLine("\nКінець програми");
            Console.ReadKey();
        }
    }
}
