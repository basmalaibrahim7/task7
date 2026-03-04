using System;

// q1
class Car
{
    public int Id;
    public string Brand;
    public double Price;

    public Car()
    {
        Id = 0;
        Brand = "Unknown";
        Price = 0;
    }

    public Car(int id)
    {
        Id = id;
        Brand = "Unknown";
        Price = 0;
    }

    public Car(int id, string brand)
    {
        Id = id;
        Brand = brand;
        Price = 0;
    }

    public Car(int id, string brand, double price)
    {
        Id = id;
        Brand = brand;
        Price = price;
    }

    public override string ToString()
    {
        return "Car: " + Id + " " + Brand + " " + Price;
    }
}
// when u make a constructor the default one disappears
// so u have to add it manually if u need it


// q2
class Calculator
{
    public int Sum(int a, int b)
    {
        return a + b;
    }

    public int Sum(int a, int b, int c)
    {
        return a + b + c;
    }

    public double Sum(double a, double b)
    {
        return a + b;
    }
}
// overloading = same name different parameters
// makes code cleaner and easier to read


// q3
class Parent3
{
    public int X;
    public int Y;

    public Parent3(int x, int y)
    {
        X = x;
        Y = y;
    }
}

class Child3 : Parent3
{
    public int Z;

    public Child3(int x, int y, int z) : base(x, y)
    {
        Z = z;
    }
}
// base() calls the parent constructor so we dont repeat the code


// q4
class Parent4
{
    public int X;
    public int Y;

    public Parent4(int x, int y)
    {
        X = x;
        Y = y;
    }

    public virtual int Product()
    {
        return X * Y;
    }
}

class Child4 : Parent4
{
    public int Z;

    public Child4(int x, int y, int z) : base(x, y)
    {
        Z = z;
    }

    public new int Product()
    {
        return X * Y * Z;
    }
}
// new = hides the parent method, if u use parent reference it calls parent method
// override = replaces the parent method even if u use parent reference


// q5
class Parent5
{
    public int X;
    public int Y;

    public Parent5(int x, int y)
    {
        X = x;
        Y = y;
    }

    public override string ToString()
    {
        return "(" + X + ", " + Y + ")";
    }
}

class Child5 : Parent5
{
    public int Z;

    public Child5(int x, int y, int z) : base(x, y)
    {
        Z = z;
    }

    public override string ToString()
    {
        return "(" + X + ", " + Y + ", " + Z + ")";
    }
}
// override ToString so when we print the object it shows something useful


// q6 and q7
interface IShape
{
    double Area { get; }
    void Draw();

    void PrintDetails()
    {
        Console.WriteLine("area = " + Area);
    }
}

class Rectangle : IShape
{
    public double Width;
    public double Height;

    public Rectangle(double w, double h)
    {
        Width = w;
        Height = h;
    }

    public double Area
    {
        get { return Width * Height; }
    }

    public void Draw()
    {
        Console.WriteLine("drawing rectangle " + Width + "x" + Height);
    }
}

class Circle : IShape
{
    public double Radius;

    public Circle(double r)
    {
        Radius = r;
    }

    public double Area
    {
        get { return Math.PI * Radius * Radius; }
    }

    public void Draw()
    {
        Console.WriteLine("drawing circle r=" + Radius);
    }
}
// cant make object from interface because it has no data
// default method in interface is new in c# 8 so u dont have to rewrite it in every class


// q8
interface IMovable
{
    void Move();
}

class MovableCar : IMovable
{
    public void Move()
    {
        Console.WriteLine("car is moving");
    }
}
// using interface reference is useful because u can change the class later without changing the code


// q9
interface IReadable
{
    void Read();
}

interface IWritable
{
    void Write();
}

class MyFile : IReadable, IWritable
{
    public void Read()
    {
        Console.WriteLine("reading file");
    }

    public void Write()
    {
        Console.WriteLine("writing file");
    }
}
// c# doesnt support multiple inheritance for classes
// but u can implement multiple interfaces


// q10
abstract class Shape
{
    public virtual void Draw()
    {
        Console.WriteLine("drawing shape");
    }

    public abstract double CalculateArea();
}

class Rect : Shape
{
    public double W;
    public double H;

    public Rect(double w, double h)
    {
        W = w;
        H = h;
    }

    public override void Draw()
    {
        Console.WriteLine("drawing rect " + W + "x" + H);
    }

    public override double CalculateArea()
    {
        return W * H;
    }
}
// virtual = has body, child can override or not
// abstract = no body, child MUST override


class Program
{
    static void Main()
    {
        // q1
        /*
        Car c1 = new Car();
        Car c2 = new Car(1);
        Car c3 = new Car(2, "Toyota");
        Car c4 = new Car(3, "BMW", 50000);
        Console.WriteLine(c1);
        Console.WriteLine(c2);
        Console.WriteLine(c3);
        Console.WriteLine(c4);
        */

        // q2
        /*
        Calculator calc = new Calculator();
        Console.WriteLine(calc.Sum(2, 3));
        Console.WriteLine(calc.Sum(1, 2, 3));
        Console.WriteLine(calc.Sum(1.5, 2.5));
        */

        // q3
        /*
        Child3 ch = new Child3(2, 3, 4);
        Console.WriteLine("X=" + ch.X + " Y=" + ch.Y + " Z=" + ch.Z);
        */

        // q4
        /*
        Child4 ch = new Child4(2, 3, 4);
        Console.WriteLine("child product: " + ch.Product());
        Parent4 p = ch;
        Console.WriteLine("parent ref product: " + p.Product());
        */

        // q5
        /*
        Parent5 p = new Parent5(3, 4);
        Child5 ch = new Child5(3, 4, 5);
        Console.WriteLine(p);
        Console.WriteLine(ch);
        */

        // q6
        /*
        Rectangle rect = new Rectangle(4, 5);
        rect.Draw();
        Console.WriteLine("area: " + rect.Area);
        */

        // q7
        /*
        Circle c = new Circle(7);
        c.Draw();
        c.PrintDetails();
        */

        // q8
        /*
        IMovable movable = new MovableCar();
        movable.Move();
        */

        // q9
        /*
        MyFile file = new MyFile();
        file.Read();
        file.Write();
        */

        // q10
        Rect r = new Rect(3, 5);
        r.Draw();
        Console.WriteLine("area: " + r.CalculateArea());


    }
}