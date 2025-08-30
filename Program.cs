//arlyson ra 1136271

internal class Program
{
    private static void Main(string[] args)
    {
        int x = 0;
        Console.WriteLine("Hello welcome to the Book Creation Menu");
        Book? b = null;
        Book? c = null;
        while (x != 4)
        {
            Console.WriteLine("\nPress 1 to create a first book;\nPress 2 to create a second book;\nPress 3 to display the book information;\nPress 4 to exit the program;\n");
            x = Convert.ToInt32(Console.ReadLine());

            switch (x)
            {
                case 1:
                    Console.WriteLine("Book created");
                    b = new Book();
                    Console.WriteLine("Enter the name of your book:");
                    b.Title = Console.ReadLine();
                    Console.WriteLine("Enter the name of Author book:");
                    b.Author = Console.ReadLine();
                    Console.WriteLine("Enter the ISBN of your book:");
                    b.ISBN = Console.ReadLine();
                    Console.WriteLine("Enter the publication date of your book:");
                    b.PublicationDate = Convert.ToInt32(Console.ReadLine());
                    break;

                case 2:
                    Console.WriteLine("Book created");
                    c = new Book();
                    Console.WriteLine("Enter the name of your book:");
                    c.Title = Console.ReadLine();
                    Console.WriteLine("Enter the name of Author book:");
                    c.Author = Console.ReadLine();
                    Console.WriteLine("Enter the ISBN of your book:");
                    c.ISBN = Console.ReadLine();
                    Console.WriteLine("Enter the publication date of your book:");
                    c.PublicationDate = Convert.ToInt32(Console.ReadLine());
                    break;

                case 3:

                    Console.WriteLine("This is yours books");
                    b.ShowInfo();
                    c.ShowInfo();
                    Console.WriteLine("\nIf you want to get a book, press 1");
                    string? g = Console.ReadLine();
                    if (g == "1")
                    {
                        Console.WriteLine("\nWhich book do you want to get? 1 or 2:");
                        string? bk = Console.ReadLine();
                        if (bk == "1")
                        {
                            if (b != null)
                            {
                                if (b._available)
                                {
                                    Console.WriteLine($"The book: {b.Title} was borrowed");
                                    b._available = false;
                                }
                                else
                                {
                                    Console.WriteLine($"The book: {b.Title} is unavailable");
                                }
                            }
                            else
                            {
                                Console.WriteLine("Book 1 has not been created yet!");
                            }
                        }

                        if (bk == "2")
                        {
                            if (c != null)
                            {
                                if (c._available)
                                {
                                    Console.WriteLine($"The book: {c.Title} was borrowed");
                                    c._available = false;
                                }
                                else
                                {
                                    Console.WriteLine($"The book: {c.Title} is unavailable");
                                }
                            }
                            else
                            {
                                Console.WriteLine("Book 2 has not been created yet!");
                            }
                        }

                    }
                    break;
                case 4:
                    Console.WriteLine("Exiting...");
                    break;


            }
        }


    }
}