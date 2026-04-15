using System;
namespace Calculadorasimples
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("----------Calculadora SENAI----------");

            Console.Write("digite o primeiro numero: ");
            double num1 = Convert.ToDouble(Console.ReadLine());

            Console.Write("digite o segundo numero: ");
            double num2 = Convert.ToDouble(Console.ReadLine());

            double soma = num1 = num2;
            Console.WriteLine($"o resultado da soma é: {soma}");
        }
    }
}