//1   
//using System;

//class Program
//{
//    static void Main()
//    {
//        Console.Write("Enter square size: ");
//        int size = int.Parse(Console.ReadLine());

//        Console.Write("Enter symbol: ");
//        char symbol = Console.ReadKey().KeyChar;

//        Console.WriteLine("\n");

//        DrawSquare(size, symbol);
//    }
//    static void DrawSquare(int size, char symbol)
//    {
//        for (int i = 0; i < size; i++)
//        {
//            for (int j = 0; j < size; j++)
//            {
//                Console.Write(symbol);
//            }
//            Console.WriteLine();
//        }
//    }
//}


//22222222222222222

//using System;
//using System.Linq;

//class Program
//{
//    static void Main()
//    {
//        Console.Write("Enter number: ");
//        int num = int.Parse(Console.ReadLine());

//        if (IsPalindrome(num))
//            Console.WriteLine("This number is a palindrome.");
//        else
//            Console.WriteLine("This number is NOT a palindrome.");
//    }
//    static bool IsPalindrome(int number)
//    {
//        string s = number.ToString();
//        string reversed = new string(s.Reverse().ToArray());
//        return s == reversed;
//    }
//}


//55555555555555555

//using System;

//class Journal
//{
//    private string name;
//    private int year;
//    private string description;
//    private string phone;
//    private string email;
//    public void InputData()
//    {
//        Console.Write("Enter journal name: ");
//        name = Console.ReadLine();

//        Console.Write("Enter foundation year: ");
//        year = int.Parse(Console.ReadLine());

//        Console.Write("Enter description: ");
//        description = Console.ReadLine();

//        Console.Write("Enter contact phone: ");
//        phone = Console.ReadLine();

//        Console.Write("Enter contact email: ");
//        email = Console.ReadLine();
//    }

//    public void PrintData()
//    {
//        Console.WriteLine("\n     Journal Info");
//        Console.WriteLine($"Name: {name}");
//        Console.WriteLine($"Foundation Year: {year}");
//        Console.WriteLine($"Description: {description}");
//        Console.WriteLine($"Phone: {phone}");
//        Console.WriteLine($"Email: {email}");
//    }

//    public string GetName() => name;
//    public void SetName(string n) => name = n;

//    public int GetYear() => year;
//    public void SetYear(int y) => year = y;

//    public string GetDescription() => description;
//    public void SetDescription(string d) => description = d;

//    public string GetPhone() => phone;
//    public void SetPhone(string p) => phone = p;

//    public string GetEmail() => email;
//    public void SetEmail(string e) => email = e;
//}

//class Program
//{
//    static void Main()
//    {
//        Journal journal = new Journal();
//        journal.InputData();
//        journal.PrintData();
//        Console.WriteLine("\nName through getter: " + journal.GetName());
//        journal.SetName("Updated Journal Name");
//        Console.WriteLine("New updated name: " + journal.GetName());
//    }
//}
