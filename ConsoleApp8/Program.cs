using System;
using System.Text;

Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;

// Частина перша

// 1
int[] even = NumberGenerators.EvenGenerator.Generate(5);
PrintArray("Парні", even);

int[] odd = NumberGenerators.OddGenerator.Generate(5);
PrintArray("Непарні", odd);

int[] prime = NumberGenerators.PrimeGenerator.Generate(5);
PrintArray("Прості", prime);

int[] fib = NumberGenerators.FibonacciGenerator.Generate(7);
PrintArray("Фібоначчі", fib);

// 2
Shapes.Triangle triangle = new Shapes.Triangle(4);
triangle.Draw();

Shapes.Rectangle rectangle = new Shapes.Rectangle(5, 3);
rectangle.Draw();

Shapes.Square square = new Shapes.Square(3);
square.Draw();

// 3
GuessGame.Game game = new GuessGame.Game();
game.Start(1, 20);

// 4
TextGen.PseudoTextGenerator generator = new TextGen.PseudoTextGenerator();
string text = generator.Generate(6, 8, 5);
Console.WriteLine("Псевдотекст: " + text);

// 5
Warehouse warehouse = new Warehouse();
warehouse.AddItem(new Item("Ноутбук", 5, 25000, ItemCategory.Electronics));
warehouse.AddItem(new Item("Стіл", 2, 4500, ItemCategory.Furniture));
warehouse.UpdateItem("Ноутбук", 4, 24000);
warehouse.RemoveItem("Стіл");
warehouse.PrintAll();

// 6
Employee emp1 = new Employee("Іван", 25, 30000);
Employee emp2 = new Employee("Олена", null, 28000);
Employee emp3 = new Employee("Максим", 30, null);

emp1.PrintInfo();
emp2.PrintInfo();
emp3.PrintInfo();

// Частина друга

// 1
Fraction f1 = new Fraction(1, 2);
Fraction f2 = new Fraction(1, 3);

Console.Write("Додавання: ");
f1.Add(f2).Print();

Console.Write("Віднімання: ");
f1.Subtract(f2).Print();

Console.Write("Множення: ");
f1.Multiply(f2).Print();

Console.Write("Ділення: ");
f1.Divide(f2).Print();

// 2
Complex c1 = new Complex(3, 2);
Complex c2 = new Complex(1, 4);

Console.Write("C1 + C2 = ");
c1.Add(c2).Print();

Console.Write("C1 - C2 = ");
c1.Subtract(c2).Print();

Console.Write("C1 * C2 = ");
c1.Multiply(c2).Print();

Console.Write("C1 / C2 = ");
c1.Divide(c2).Print();

// 3
Birthday birthday = new Birthday(1, 4, 2000);
Console.WriteLine("День тижня народження: " + birthday.GetBirthDayOfWeek());
Console.WriteLine("День тижня у 2025 році: " + birthday.GetDayOfWeekInYear(2025));
Console.WriteLine("Днів до наступного ДН: " + birthday.DaysUntilNextBirthday());

void PrintArray(string title, int[] arr)
{
    Console.Write(title + ": ");
    for (int i = 0; i < arr.Length; i++)
    {
        Console.Write(arr[i]);
        if (i < arr.Length - 1)
        {
            Console.Write(", ");
        }
    }
    Console.WriteLine();
}

// Частина перша

// 1
namespace NumberGenerators
{
    class EvenGenerator
    {
        public static int[] Generate(int count)
        {
            int[] res = new int[count];
            for (int i = 0; i < count; i++)
            {
                res[i] = i * 2;
            }
            return res;
        }
    }

    class OddGenerator
    {
        public static int[] Generate(int count)
        {
            int[] res = new int[count];
            for (int i = 0; i < count; i++)
            {
                res[i] = i * 2 + 1;
            }
            return res;
        }
    }

    class PrimeGenerator
    {
        public static int[] Generate(int count)
        {
            int[] res = new int[count];
            int found = 0;
            int num = 2;

            while (found < count)
            {
                bool isPrime = true;
                for (int i = 2; i * i <= num; i++)
                {
                    if (num % i == 0)
                    {
                        isPrime = false;
                        break;
                    }
                }

                if (isPrime)
                {
                    res[found] = num;
                    found++;
                }
                num++;
            }
            return res;
        }
    }

    class FibonacciGenerator
    {
        public static int[] Generate(int count)
        {
            int[] res = new int[count];
            if (count > 0) res[0] = 0;
            if (count > 1) res[1] = 1;

            for (int i = 2; i < count; i++)
            {
                res[i] = res[i - 1] + res[i - 2];
            }
            return res;
        }
    }
}

// 2
namespace Shapes
{
    class Triangle
    {
        private int height;

        public Triangle(int height)
        {
            this.height = height;
        }

        public void Draw()
        {
            for (int i = 1; i <= height; i++)
            {
                for (int j = 0; j < i; j++)
                {
                    Console.Write("*");
                }
                Console.WriteLine();
            }
        }
    }

    class Rectangle
    {
        private int width;
        private int height;

        public Rectangle(int width, int height)
        {
            this.width = width;
            this.height = height;
        }

        public void Draw()
        {
            for (int i = 0; i < height; i++)
            {
                for (int j = 0; j < width; j++)
                {
                    Console.Write("*");
                }
                Console.WriteLine();
            }
        }
    }

    class Square
    {
        private int side;

        public Square(int side)
        {
            this.side = side;
        }

        public void Draw()
        {
            for (int i = 0; i < side; i++)
            {
                for (int j = 0; j < side; j++)
                {
                    Console.Write("*");
                }
                Console.WriteLine();
            }
        }
    }
}

// 3
namespace GuessGame
{
    class Game
    {
        public void Start(int min, int max)
        {
            Console.WriteLine("Загадайте число від " + min + " до " + max);
            int low = min;
            int high = max;

            while (low <= high)
            {
                int mid = (low + high) / 2;
                Console.Write("Це " + mid + "? (1 - так, 2 - більше, 3 - менше): ");
                string ans = Console.ReadLine() ?? "";

                if (ans == "1")
                {
                    Console.WriteLine("Вгадав!");
                    break;
                }
                else if (ans == "2")
                {
                    low = mid + 1;
                }
                else if (ans == "3")
                {
                    high = mid - 1;
                }
            }
        }
    }
}

// 4
namespace TextGen
{
    class PseudoTextGenerator
    {
        private string vowels = "аеиіоуюя";
        private string consonants = "бвгджзйклмнпрстфхцчшщ";
        private Random rnd = new Random();

        public string Generate(int vowelCount, int consonantCount, int maxWordLength)
        {
            string result = "";
            int currentWordLen = 0;
            int vLeft = vowelCount;
            int cLeft = consonantCount;

            while (vLeft > 0 || cLeft > 0)
            {
                bool pickVowel;
                if (vLeft > 0 && cLeft > 0)
                {
                    pickVowel = rnd.Next(2) == 0;
                }
                else
                {
                    pickVowel = vLeft > 0;
                }

                if (pickVowel)
                {
                    result += vowels[rnd.Next(vowels.Length)];
                    vLeft--;
                }
                else
                {
                    result += consonants[rnd.Next(consonants.Length)];
                    cLeft--;
                }

                currentWordLen++;
                if (currentWordLen >= maxWordLength && (vLeft > 0 || cLeft > 0))
                {
                    result += " ";
                    currentWordLen = 0;
                }
            }

            return result;
        }
    }
}

// 5
enum ItemCategory
{
    Electronics,
    Furniture,
    Food
}

struct Item
{
    public string Name;
    public int Quantity;
    public double Price;
    public ItemCategory Category;

    public Item(string name, int quantity, double price, ItemCategory category)
    {
        Name = name;
        Quantity = quantity;
        Price = price;
        Category = category;
    }
}

class Warehouse
{
    private Item[] items = new Item[100];
    private int count = 0;

    public void AddItem(Item item)
    {
        if (count < items.Length)
        {
            items[count] = item;
            count++;
        }
    }

    public void RemoveItem(string name)
    {
        for (int i = 0; i < count; i++)
        {
            if (items[i].Name == name)
            {
                for (int j = i; j < count - 1; j++)
                {
                    items[j] = items[j + 1];
                }
                count--;
                break;
            }
        }
    }

    public void UpdateItem(string name, int newQuantity, double newPrice)
    {
        for (int i = 0; i < count; i++)
        {
            if (items[i].Name == name)
            {
                items[i].Quantity = newQuantity;
                items[i].Price = newPrice;
                break;
            }
        }
    }

    public void PrintAll()
    {
        for (int i = 0; i < count; i++)
        {
            Console.WriteLine(items[i].Name + " | " + items[i].Category + " | Кількість: " + items[i].Quantity + " | Ціна: " + items[i].Price);
        }
    }
}

// 6
struct Employee
{
    public string Name;
    public int? Age;
    public double? Salary;

    public Employee(string name, int? age, double? salary)
    {
        Name = name;
        Age = age;
        Salary = salary;
    }

    public void PrintInfo()
    {
        string ageText = "не вказано";
        if (Age != null)
        {
            ageText = Age.ToString();
        }

        string salaryText = "не вказано";
        if (Salary != null)
        {
            salaryText = Salary.ToString();
        }

        Console.WriteLine("Ім'я: " + Name + ", Вік: " + ageText + ", Зарплата: " + salaryText);
    }
}

// Частина друга

// 1
struct Fraction
{
    public int Numerator;
    public int Denominator;

    public Fraction(int numerator, int denominator)
    {
        Numerator = numerator;
        if (denominator == 0)
        {
            Denominator = 1;
        }
        else
        {
            Denominator = denominator;
        }
    }

    public Fraction Add(Fraction other)
    {
        return new Fraction(Numerator * other.Denominator + other.Numerator * Denominator, Denominator * other.Denominator);
    }

    public Fraction Subtract(Fraction other)
    {
        return new Fraction(Numerator * other.Denominator - other.Numerator * Denominator, Denominator * other.Denominator);
    }

    public Fraction Multiply(Fraction other)
    {
        return new Fraction(Numerator * other.Numerator, Denominator * other.Denominator);
    }

    public Fraction Divide(Fraction other)
    {
        return new Fraction(Numerator * other.Denominator, Denominator * other.Numerator);
    }

    public void Print()
    {
        Console.WriteLine(Numerator + "/" + Denominator);
    }
}

// 2
struct Complex
{
    public double Real;
    public double Imaginary;

    public Complex(double real, double imaginary)
    {
        Real = real;
        Imaginary = imaginary;
    }

    public Complex Add(Complex other)
    {
        return new Complex(Real + other.Real, Imaginary + other.Imaginary);
    }

    public Complex Subtract(Complex other)
    {
        return new Complex(Real - other.Real, Imaginary - other.Imaginary);
    }

    public Complex Multiply(Complex other)
    {
        double r = Real * other.Real - Imaginary * other.Imaginary;
        double i = Real * other.Imaginary + Imaginary * other.Real;
        return new Complex(r, i);
    }

    public Complex Divide(Complex other)
    {
        double denom = other.Real * other.Real + other.Imaginary * other.Imaginary;
        double r = (Real * other.Real + Imaginary * other.Imaginary) / denom;
        double i = (Imaginary * other.Real - Real * other.Imaginary) / denom;
        return new Complex(r, i);
    }

    public void Print()
    {
        if (Imaginary >= 0)
        {
            Console.WriteLine(Real + " + " + Imaginary + "i");
        }
        else
        {
            Console.WriteLine(Real + " - " + Math.Abs(Imaginary) + "i");
        }
    }
}

// 3
struct Birthday
{
    public DateTime Date;

    public Birthday(int day, int month, int year)
    {
        Date = new DateTime(year, month, day);
    }

    public string GetBirthDayOfWeek()
    {
        return Date.DayOfWeek.ToString();
    }

    public string GetDayOfWeekInYear(int year)
    {
        DateTime dt = new DateTime(year, Date.Month, Date.Day);
        return dt.DayOfWeek.ToString();
    }

    public int DaysUntilNextBirthday()
    {
        DateTime today = DateTime.Today;
        DateTime next = new DateTime(today.Year, Date.Month, Date.Day);
        if (next < today)
        {
            next = next.AddYears(1);
        }
        return (next - today).Days;
    }
}