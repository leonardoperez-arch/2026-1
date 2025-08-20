int f = 0;
int r = 1;


Console.WriteLine("Escribe numero: ");
f = int.Parse(Console.ReadLine()??"");

if (f < 0)
{
    Console.WriteLine("El numero es menor que cero.");
    return;
}
else
{
    for (int i = 1; i <= f; i++)
    {
        r = r * i;
    } 
    Console.WriteLine(r);
}