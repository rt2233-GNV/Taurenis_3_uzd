using System;

namespace uzd3
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Ievadi katetes a garumu");
            double a = double.Parse(Console.ReadLine());
            Console.WriteLine("Ievadi katetes b garumu");
            double b = double.Parse(Console.ReadLine());

            double c = Math.Sqrt(a * a + b * b);
            double S = a * b / 2;
            double P = a + b + c;

            Console.WriteLine("Hipotenūzas c garums ir " + c);
            Console.WriteLine("Laukums S ir " + S);
            Console.WriteLine("Perimetrs P ir " + P); // komentārs
        }
    }
}