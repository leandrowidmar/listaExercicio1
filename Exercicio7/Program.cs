using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercicio7
{
    class Program
    {
        static void Main(string[] args)
        {
            double horasSegunda = 8.0;
            double horasTerca = 7.50;
            double horasQuarta = 8.00;
            double horasQuinta = 9.00;
            double horasSexta = 6.00;

            double horasTotais = horasSegunda + horasTerca + horasQuarta + horasQuinta + horasSexta;
            double mediaHoras = (horasSegunda + horasTerca + horasQuarta + horasQuinta + horasSexta) / 5;

            double horasNormais = horasTotais * 50.00;
            double horasextras;
            double totalReceber = horasNormais;

            Console.WriteLine("-------------------------------------");
            Console.WriteLine("Relatório semanal de horas");
            Console.WriteLine("-------------------------------------");
            Console.WriteLine($"Segunda Feira: {horasSegunda:f2}");
            Console.WriteLine($"Terça feira: {horasTerca:f2}");
            Console.WriteLine($"Quarta Feira: {horasQuarta:f2}");
            Console.WriteLine($"Quinta Feira: {horasQuinta:f2}");
            Console.WriteLine($"Sexta Feira: {horasSexta:f2}");

            Console.WriteLine($"Total de horas:     38.50    50/h");
            Console.WriteLine($"Horas extras:       0.00  R$ 75/h");
            Console.WriteLine($"TOTAL A RECEBER R$ {totalReceber.ToString("n2")}");
       
        }
    }
}
