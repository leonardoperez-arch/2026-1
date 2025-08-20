public class Persona 
{ 
    public string Name { get; set; }  
    public int Edad { get; set; } 
    public string Pais { get; set; }

    public Persona(string nombre, int edad, string pais) 
    { 
        Name = nombre;
        Edad = edad;    
        Pais = pais;    
    }

    public void Show()
    {
        Console.Write("Nombre: ");
        Console.WriteLine(Name);
        Console.Write("Edad: ");
        Console.WriteLine(Edad);
    }

    public void ShowPais()
    {
        Console.Write("Pais: ");
        Console.WriteLine(Pais);
    }

}
