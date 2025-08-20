public class Square : Rectangulo
{
    public Square(double lado) : base(lado, lado) 
    {
    }

    public override double Area()
    {
        return Base * Base;
    }
    public override double Perimetro()
    {
        return 2 * (Base + Base);
    }
}
