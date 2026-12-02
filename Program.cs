using System;

class City
{
    string name, country, phone;
    int population;
    string[] districts;

    public void Input()
    {
        Console.Write("City: ");
        name = Console.ReadLine();

        Console.Write("Country: ");
        country = Console.ReadLine();

        Console.Write("Population: ");
        population = Convert.ToInt32(Console.ReadLine());

        Console.Write("Phone code: ");
        phone = Console.ReadLine();

        Console.Write("Number of districts: ");
        int n = Convert.ToInt32(Console.ReadLine());

        districts = new string[n];

        for (int i = 0; i < n; i++)
        {
            Console.Write("District: ");
            districts[i] = Console.ReadLine();
        }
    }

    public void Output()
    {
        Console.WriteLine("City: " + name);
        Console.WriteLine("Country: " + country);
        Console.WriteLine("Population: " + population);
        Console.WriteLine("Phone: " + phone);

        foreach (string d in districts)
            Console.WriteLine(d);
    }

    public string GetName() { return name; }
    public void SetName(string n) { name = n; }
    public int GetPopulation() { return population; }
    public void SetPopulation(int p) { population = p; }
}

class Employee
{
    string name, phone, email, position, duties;
    DateTime birth;

    public void Input()
    {
        Console.Write("Full name: ");
        name = Console.ReadLine();

        Console.Write("Birth date: ");
        birth = Convert.ToDateTime(Console.ReadLine());

        Console.Write("Phone: ");
        phone = Console.ReadLine();

        Console.Write("Email: ");
        email = Console.ReadLine();

        Console.Write("Position: ");
        position = Console.ReadLine();

        Console.Write("Duties: ");
        duties = Console.ReadLine();
    }

    public void Output()
    {
        Console.WriteLine("Name: " + name);
        Console.WriteLine("Birth: " + birth.ToShortDateString());
        Console.WriteLine("Phone: " + phone);
        Console.WriteLine("Email: " + email);
        Console.WriteLine("Position: " + position);
        Console.WriteLine("Duties: " + duties);
    }

    public string GetName() { return name; }
    public void SetName(string n) { name = n; }
    public string GetEmail() { return email; }
    public void SetEmail(string e) { email = e; }
}

class Airplane
{
    string name, manufacturer, type;
    int year;

    public Airplane()
    {
        name = "";
        manufacturer = "";
        type = "";
        year = 0;
    }

    public Airplane(string n, string m, int y, string t)
    {
        name = n;
        manufacturer = m;
        year = y;
        type = t;
    }

    public void Input()
    {
        Console.Write("Name: ");
        name = Console.ReadLine();

        Console.Write("Manufacturer: ");
        manufacturer = Console.ReadLine();

        Console.Write("Year: ");
        year = Convert.ToInt32(Console.ReadLine());

        Console.Write("Type: ");
        type = Console.ReadLine();
    }

    public void Input(string n, string m, int y, string t)
    {
        name = n;
        manufacturer = m;
        year = y;
        type = t;
    }

    public void Output()
    {
        Console.WriteLine(name);
        Console.WriteLine(manufacturer);
        Console.WriteLine(year);
        Console.WriteLine(type);
    }

    public string GetName() { return name; }
    public void SetName(string n) { name = n; }
}

class Matrix
{
    int[,] a;

    public Matrix(int n, int m)
    {
        a = new int[n, m];
    }

    public Matrix(int[,] b)
    {
        a = b;
    }

    public void Input()
    {
        for (int i = 0; i < a.GetLength(0); i++)
            for (int j = 0; j < a.GetLength(1); j++)
            {
                Console.Write("Number: ");
                a[i, j] = Convert.ToInt32(Console.ReadLine());
            }
    }

    public void Input(int[,] b)
    {
        a = b;
    }

    public void Output()
    {
        for (int i = 0; i < a.GetLength(0); i++)
        {
            for (int j = 0; j < a.GetLength(1); j++)
                Console.Write(a[i, j] + " ");

            Console.WriteLine();
        }
    }

    public void Output(string text)
    {
        Console.WriteLine(text);
        Output();
    }

    public int Max()
    {
        int max = a[0, 0];

        foreach (int x in a)
            if (x > max)
                max = x;

        return max;
    }

    public int Min()
    {
        int min = a[0, 0];

        foreach (int x in a)
            if (x < min)
                min = x;

        return min;
    }
}

class Vector
{
    public static int[] Add(int[] a, int[] b)
    {
        int n = Math.Max(a.Length, b.Length);
        int[] c = new int[n];

        for (int i = 0; i < n; i++)
            c[i] = (i < a.Length ? a[i] : 0) +
                   (i < b.Length ? b[i] : 0);

        return c;
    }

    public static int[] Sub(int[] a, int[] b)
    {
        int n = Math.Max(a.Length, b.Length);
        int[] c = new int[n];

        for (int i = 0; i < n; i++)
            c[i] = (i < a.Length ? a[i] : 0) -
                   (i < b.Length ? b[i] : 0);

        return c;
    }

    public static int Dot(int[] a, int[] b)
    {
        int sum = 0;

        for (int i = 0; i < Math.Min(a.Length, b.Length); i++)
            sum += a[i] * b[i];

        return sum;
    }

    public static int[,] Add(int[,] a, int[,] b)
    {
        int n = Math.Max(a.GetLength(0), b.GetLength(0));
        int m = Math.Max(a.GetLength(1), b.GetLength(1));
        int[,] c = new int[n, m];

        for (int i = 0; i < n; i++)
            for (int j = 0; j < m; j++)
                c[i, j] =
                    (i < a.GetLength(0) && j < a.GetLength(1) ? a[i, j] : 0) +
                    (i < b.GetLength(0) && j < b.GetLength(1) ? b[i, j] : 0);

        return c;
    }

    public static int[,] Sub(int[,] a, int[,] b)
    {
        int n = Math.Max(a.GetLength(0), b.GetLength(0));
        int m = Math.Max(a.GetLength(1), b.GetLength(1));
        int[,] c = new int[n, m];

        for (int i = 0; i < n; i++)
            for (int j = 0; j < m; j++)
                c[i, j] =
                    (i < a.GetLength(0) && j < a.GetLength(1) ? a[i, j] : 0) -
                    (i < b.GetLength(0) && j < b.GetLength(1) ? b[i, j] : 0);

        return c;
    }

    public static int Dot(int[,] a, int[,] b)
    {
        int sum = 0;

        for (int i = 0; i < Math.Min(a.GetLength(0), b.GetLength(0)); i++)
            for (int j = 0; j < Math.Min(a.GetLength(1), b.GetLength(1)); j++)
                sum += a[i, j] * b[i, j];

        return sum;
    }
}

class Program
{
    static int Product(int a, int b)
    {
        int result = 1;

        for (int i = a; i <= b; i++)
            result *= i;

        return result;
    }

    static bool Fibonacci(int n)
    {
        int a = 0, b = 1;

        while (a < n)
        {
            int c = a + b;
            a = b;
            b = c;
        }

        return a == n;
    }

    static void Sort(int[] a, bool ascending)
    {
        for (int i = 0; i < a.Length; i++)
            for (int j = i + 1; j < a.Length; j++)
                if ((ascending && a[i] > a[j]) ||
                    (!ascending && a[i] < a[j]))
                {
                    int temp = a[i];
                    a[i] = a[j];
                    a[j] = temp;
                }
    }

    static void Main()
    {
        Console.WriteLine("1 - Product");
        Console.WriteLine("2 - Fibonacci");
        Console.WriteLine("3 - Sorting");
        Console.WriteLine("4 - City");
        Console.WriteLine("5 - Employee");
        Console.WriteLine("6 - Airplane");
        Console.WriteLine("7 - Matrix");
        Console.WriteLine("8 - Vector");
        Console.Write("Choose task: ");

        int choice = Convert.ToInt32(Console.ReadLine());

        switch (choice)
        {
            case 1:
                Console.Write("First number: ");
                int a = Convert.ToInt32(Console.ReadLine());

                Console.Write("Second number: ");
                int b = Convert.ToInt32(Console.ReadLine());

                Console.WriteLine("Product: " + Product(a, b));
                break;

            case 2:
                Console.Write("Enter number: ");
                int n = Convert.ToInt32(Console.ReadLine());

                Console.WriteLine(Fibonacci(n));
                break;

            case 3:
                int[] arr = { 5, 2, 8, 1, 9, 3 };

                Console.Write("1 - Ascending, 2 - Descending: ");
                int sort = Convert.ToInt32(Console.ReadLine());

                Sort(arr, sort == 1);

                foreach (int x in arr)
                    Console.Write(x + " ");
                break;

            case 4:
                City city = new City();
                city.Input();
                city.Output();
                break;

            case 5:
                Employee employee = new Employee();
                employee.Input();
                employee.Output();
                break;

            case 6:
                Airplane plane = new Airplane();
                plane.Input();
                plane.Output();
                break;

            case 7:
                Matrix matrix = new Matrix(2, 3);
                matrix.Input();
                matrix.Output();

                Console.WriteLine("Maximum: " + matrix.Max());
                Console.WriteLine("Minimum: " + matrix.Min());
                break;

            case 8:
                int[] v1 = { 1, 2, 3 };
                int[] v2 = { 4, 5 };

                Console.WriteLine("Addition: " + string.Join(" ", Vector.Add(v1, v2)));
                Console.WriteLine("Subtraction: " + string.Join(" ", Vector.Sub(v1, v2)));
                Console.WriteLine("Dot product: " + Vector.Dot(v1, v2));

                break;
        }
    }
}
