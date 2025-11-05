using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercicio9
{
    class Program
    {
        static void Main(string[] args)
        {
            // Dados do aluno
            string nomeCompleto = "Ana Paula Santos";
            int idade = 20;
            long matricula = 202501234;
            string curso = "Ciência da Computação";
            int periodo = 3;

            // Notas
            decimal nota1 = 8.5m;
            decimal nota2 = 7.0m;
            decimal nota3 = 6.5m;

            decimal notaMedia = (nota1 + nota2 + nota3) / 3;


            if (notaMedia >= 7)
            {
                Console.WriteLine($"Status Aprovado.\n Nota: {notaMedia:f2}");
            }

            else if(notaMedia >= 5)
            {
                Console.WriteLine($"Status em Recuperação.\n Nota: {notaMedia:f2}");
            }
            else if(notaMedia < 5)
            {
                Console.WriteLine($"Status Reprovado.\n Nota: {notaMedia:f2}");
            }


            //Cálculos:
            //Média das notas
            //Status: "Aprovado"(>= 7), "Recuperação"(5 - 6.9), "Reprovado"(< 5)
            //Pontos necessários para aprovação(se em recuperação)


            // TODO: Implemente os cálculos

            // TODO: Crie um relatório bonito e completo
        }
    }
}
