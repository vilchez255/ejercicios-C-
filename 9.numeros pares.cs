using System;

public class ExplicacionGeneral
{

    public void ImprimirPares()
    {
        Console.WriteLine("Imprimiendo los números pares del 1 al 50:");

        for (int i = 1; i <= 50; i++)
        {

            if (i % 2 == 0)
            {
                Console.WriteLine(i);
            }
        }
    }
}

class Program
{
    static void Main(string[] args)
    {
        ExplicacionGeneral miClase = new ExplicacionGeneral();

        miClase.ImprimirPares();

        Console.WriteLine("\nPresiona cualquier tecla para salir.");
        Console.ReadKey();
    }
}