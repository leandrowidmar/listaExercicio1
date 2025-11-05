using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercicio1
{
    class Program
    {
        public static void Main(string[] args)
        {
            int numero1 = 20;
            int numero2 = 3;

            int soma = numero1 + numero2;
            int subtracao = numero1 - numero2;
            int multiplicacao = numero1 * numero2;
            int divisao = numero1 / numero2;
            int resto = numero1 % numero2;



            // TODO: Calcule e exiba cada operação
            Console.WriteLine($"numero 1 = {numero1}");
            Console.WriteLine($"numero 2 = {numero2}\n");

            Console.WriteLine($"Soma: {numero1} + {numero2} = {soma}");
            Console.WriteLine($"Subtração: {numero1} - {numero2} = {subtracao}");
            Console.WriteLine($"Multiplicacão: {numero1} x {numero2} = {multiplicacao}");
            Console.WriteLine($"Divisão: {numero1} / {numero2} = {divisao}");
            Console.WriteLine($"Resto: {numero1} % {numero2} = {divisao}");
            Console.ReadLine();
        }
    }
}
