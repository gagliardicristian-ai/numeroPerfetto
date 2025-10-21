using System;

namespace numero_perfetto
{
    internal class Program
    {
        static void N_Perfetto(int numero)
        {
            int somma = 0;

            
            for (int i = 1; i < numero; i++)
            {
                if (numero % i == 0)
                    somma += i;
            }

            if (somma == numero)
                Console.WriteLine("e perfetto");
            else
                Console.WriteLine("non e perfetto");
        }

        static void Main(string[] args)
        {
            Console.Write("inserisci un numero: ");
            int numero = Convert.ToInt32(Console.ReadLine());
            N_Perfetto(numero);
        }
    }
}
