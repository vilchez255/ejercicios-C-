using System;

public class ExplicacionGeneral
{

    public void TablaMultiplicarSiete()
    {
        Console.WriteLine("--- Tabla de multiplicar del 7 ---");
        for (int i = 1; i <= 10; i++)
        {
            Console.WriteLine($"7 x {i} = {7 * i}");
        }
        Console.WriteLine();
    }
}

class Program
{
    static void Main(string[] args)
    {

        ExplicacionGeneral ejercicios = new ExplicacionGeneral();

        ejercicios.TablaMultiplicarSiete();

        Console.WriteLine("Presiona cualquier tecla para salir...");
        Console.ReadKey();
    }
}