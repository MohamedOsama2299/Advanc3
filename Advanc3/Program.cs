namespace Advanc3
{
    internal class Program
    {
        public static void PrintList(List<Book> books, params Func<Book, string>[] selectors)
        {
            Console.WriteLine();
            foreach (var book in books)
            {
                foreach (var selector in selectors)
                {
                    Console.WriteLine(selector(book));
                }
                Console.WriteLine("---------------------------");
            }
            Console.WriteLine();
        }

        static void Main(string[] args)
        {
            #region Part 01:
            //List<Book> books = new List<Book>()
            //{
            //    new Book("978-3-16-148410-0", "C# Basics", new string[] {"Ali", "Omar"}, new DateTime(2023, 5, 1), 250.5),
            //    new Book("978-1-4028-9462-6", "Java Advanced", new string[] {"Mona"}, new DateTime(2022, 3, 10), 300.0),
            //    new Book("978-0-596-52068-7", "Python for Everyone", new string[] {"Ahmed", "Sara"}, new DateTime(2024, 1, 15), 200.75)
            //};
            //foreach (var book in books)
            //{
            //    Console.WriteLine("Title: " + BookFnction.GetTitle(book));
            //    Console.WriteLine("Authors: " + BookFnction.GetAuthor(book));
            //    Console.WriteLine("Price: " + BookFnction.GetPrice(book));
            //    Console.WriteLine("---------------------------");
            //}
            //Console.ReadLine(); 
            #endregion

            Func<Book, string> getTitle = book => book.Title;
            Func<Book, string> getAuthor = book => book.Authors.Length > 0 ? book.Authors[0] : "No Author";
            Func<Book, string> getPrice = book => book.Price > 0 ? book.Price.ToString("C") : "Price not available";
            List<Book> books = new List<Book>()
            {
                new Book("978-3-16-148410-0", "C# Basics", new string[] {"Ali", "Omar"}, new DateTime(2023, 5, 1), 250.5),
                new Book("978-1-4028-9462-6", "Java Advanced", new string[] {"Mona"}, new DateTime(2022, 3, 10), 300.0),
                new Book("978-0-596-52068-7", "Python for Everyone", new string[] {"Ahmed", "Sara"}, new DateTime(2024, 1, 15), 200.75)
            };
            PrintList(books, getTitle, getAuthor, getPrice);
        }
    }
}