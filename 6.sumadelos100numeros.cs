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

    public void SumaPrimerosCienNumeros()
    {
        Console.WriteLine("--- Suma de los primeros 100 números ---");
        int suma = 0;
        for (int i = 1; i <= 100; i++)
        {
            suma += i;
        }

        Console.WriteLine($"La suma de los números del 1 al 100 es: {suma}");
        Console.WriteLine();
    }
}


class Program
{
    static void Main(string[] args)
    {

        ExplicacionGeneral ejercicios = new ExplicacionGeneral();

        ejercicios.SumaPrimerosCienNumeros();

    }
}