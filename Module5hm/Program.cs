namespace Module5hm
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Testing Magazine Class ===");
            Magazine mag1 = new Magazine("Science", 2000, "Scientific magazine", "380441234567", "science@mail.com", 15);
            Magazine mag2 = new Magazine("Technology", 2010, "Technical magazine", "380447654321", "tech@mail.com", 20);

            Console.WriteLine(mag1);
            Console.WriteLine(mag2);

            mag1 = mag1 + 5;
            Console.WriteLine($"After adding employees: {mag1}");

            Console.WriteLine($"mag1 == mag2: {mag1 == mag2}");
            Console.WriteLine($"mag1 > mag2: {mag1 > mag2}");

            Console.WriteLine("\n=== Testing Shop Class ===");
            Shop shop1 = new Shop("Supermarket", "Central St, 1", "Groceries", "380441111111", "shop1@mail.com", 200.5);
            Shop shop2 = new Shop("Tech House", "Technical St, 5", "Electronics", "380442222222", "shop2@mail.com", 350.2);

            Console.WriteLine(shop1);
            Console.WriteLine(shop2);

            shop1 = shop1 + 50.5;
            Console.WriteLine($"After increasing area: {shop1}");

            Console.WriteLine($"shop1 == shop2: {shop1 == shop2}");
            Console.WriteLine($"shop1 < shop2: {shop1 < shop2}");

            Console.WriteLine("\n=== Testing ReadingList ===");
            ReadingList myList = new ReadingList();

            myList += new Book("1984", "George Orwell", 1949, "Dystopian");
            myList += new Book("Harry Potter", "J.K. Rowling", 1997, "Fantasy");
            myList += new Book("The Master and Margarita", "Mikhail Bulgakov", 1967, "Novel");

            myList.DisplayBooks();

            Book testBook = new Book("1984", "George Orwell", 1949, "Dystopian");
            Console.WriteLine($"Book '1984' in list: {myList.Contains(testBook)}");

            myList -= testBook;
            myList.DisplayBooks();

            Console.WriteLine("\n=== Testing TemperatureArray ===");
            TemperatureArray weekTemperatures = new TemperatureArray();

            weekTemperatures[0] = 15.5;
            weekTemperatures[1] = 16.2;
            weekTemperatures[2] = 17.8;
            weekTemperatures[3] = 18.1;
            weekTemperatures[4] = 19.3;
            weekTemperatures[5] = 20.5;
            weekTemperatures[6] = 21.2;

            weekTemperatures.Monday = 16.0;

            weekTemperatures.DisplayTemperatures();

            Console.WriteLine("\n=== Testing Fraction ===");
            Fraction f1 = new Fraction(1, 2);
            Fraction f2 = new Fraction(3, 4);

            Console.WriteLine($"f1 = {f1}");
            Console.WriteLine($"f2 = {f2}");
            Console.WriteLine($"f1 + f2 = {f1 + f2}");
            Console.WriteLine($"f1 - f2 = {f1 - f2}");
            Console.WriteLine($"f1 * f2 = {f1 * f2}");
            Console.WriteLine($"f1 / f2 = {f1 / f2}");
            Console.WriteLine($"f1 == f2: {f1 == f2}");
            Console.WriteLine($"f1 != f2: {f1 != f2}");

            Console.WriteLine("\n=== Testing Product ===");
            Product apple = new Product("Apples", 100, 25.50m);
            Product banana = new Product("Bananas", 50, 35.75m);

            Console.WriteLine(apple);
            Console.WriteLine(banana);

            apple = apple + 50;
            Console.WriteLine($"After addition: {apple}");

            banana = banana - 10;
            Console.WriteLine($"After subtraction: {banana}");

            Console.WriteLine($"Prices are equal: {apple == banana}");
            Console.WriteLine($"More apples than bananas: {apple > banana}");
        }
    }
}
