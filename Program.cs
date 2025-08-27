using System;
using System.Threading;

class Program
{
    static void Main()
    {
        Console.WriteLine("Diga a quantidade de calculos: ");
        int qtdCalculo = Convert.ToInt32(Console.ReadLine());
        for (int i = 0; i < qtdCalculo; i++)
        {
            Console.WriteLine("Diga um numero: ");
            int x = Convert.ToInt32(Console.ReadLine());

            int threadName = i + 1;
            Thread thread = new Thread(() => CalcularFatorial(x, threadName));
            thread.Start();

            

        }
    }

    static void CalcularFatorial(int x, int threadName)
    {
        int resultado;
        resultado = 1;
        while (x > 0)
        {
            resultado *= x;
            x--;
        }
            Console.WriteLine($"Thread: {threadName} = {resultado}");

        
    }
}

