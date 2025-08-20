using System.Drawing;

public class Cuadrado
{
    public float Lado { get; set; }

    public Cuadrado(float lado)
    {
            Lado = lado;
    }

    public void Show()
    {
        Console.Write("Perimetro: ");
        Console.WriteLine(4 * Lado);
        Console.Write("Area: ");
        Console.WriteLine(Lado * Lado);
    }
}

public class Rectangulo
{ 
    public double Base { get; set; }
    public double Height { get; set; }

    public Rectangulo(double b, double h) 
    {
        Base = b;
        Height = h;
    }

    public virtual double Area() 
    {
        return Base * Height;
    }

    public virtual double Perimetro()
    {
        return 2 * (Base * Height);
    }
}