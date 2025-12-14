using System;

class Program
{
    static void Main()
    {
        int[] numeros = { 4, 22, 2, 15, 6 };
        int mayor = numeros[0];

        for (int i = 1; i < numeros.Length; i++)
        {
            if (numeros[i] > mayor)
            {
                mayor = numeros[i];
            }
        }

        Console.WriteLine("El número mayor es: " + mayor);
        Console.ReadKey();
    }
}
