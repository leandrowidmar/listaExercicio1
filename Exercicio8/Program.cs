using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace Exercicio8
{
    class Program
    {
        static void Main(string[] args)
        {

            string idadeStr = "25";
            string alturaStr = "1,75";
            string pesoStr = "70,5";
            string nomeStr = "   ";
            string emailStr = "joao@email";


            if (int.TryParse(idadeStr, out int idade) && idade >= 0 && idade <= 150)
            {
                Console.WriteLine($"A idade {idadeStr} é valida");
            }

            if (double.TryParse(alturaStr, out double altura) && altura >= 0.5 && altura <= 3.0)
            {
                Console.WriteLine($"A altura {altura} é valida");
            }

            if (double.TryParse(pesoStr, out double peso) && peso >= 2 && peso <= 500)
            {
                Console.WriteLine($"O peso {peso} é valido");
            }

            if (string.IsNullOrWhiteSpace(nomeStr))
            {
                Console.WriteLine($"Nome: Campo obrigatório não preenchido");
            }

            if (emailStr.Contains("@") && emailStr.Contains("."))
            {
                Console.WriteLine($"✓ Email: {emailStr} - Válido");
            }
            else
            {
                Console.WriteLine($"Email não é valido");
            }
         
        }
    }
}