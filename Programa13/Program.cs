namespace Programa13;

class Program
{
    static void Main()
    {
        var nombre = BuscarNombre(2);

        if (nombre is null)
        {
            Console.WriteLine("No encontrado");
        }
        else
        {
            Console.WriteLine(nombre);
        }

        Console.WriteLine("Fin ejemplo 6");
    }

    static string? BuscarNombre(int id)
    {
        return id == 1 ? "Diego" : null;
    }

}
