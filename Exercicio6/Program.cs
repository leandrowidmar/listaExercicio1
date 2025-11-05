using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercicio6
{
    class Program
    {
        static void Main(string[] args)
        {
            // 1. Conversão Implícita
            byte numeroPequeno = 50;
            int numeroMedio = Convert.ToInt16(numeroPequeno);/* Converta de byte */
            long numeroGrande = Convert.ToInt32(numeroMedio);/* Converta de int */
            double numeroDecimal = Convert.ToDouble(numeroGrande);/* Converta de int */

            // 2. Conversão Explícita (Cast)
            double pi = 3.14159;
            int piInteiro = Convert.ToInt32(pi);
            double piArredondado = Math.Round(pi); /* Arredonde e converta */

            // 3. Parse e TryParse
            string texto1 = "42";
            string texto2 = "abc";

            int.TryParse(texto1, out int numero1);
            
            int.TryParse(texto2, out int numero2);
            

            // Parse (pode gerar erro)
            
            int numero = 10; /* Parse texto1 */
            string numero10 = numero.ToString();     
            
            // TryParse (seguro)
            
            bool sucesso = int.TryParse(numero10, out int numero100); /* TryParse texto2 */

            // 4. ToString
            int idade = 25;
            
            string idadeTexto = Convert.ToString(idade); /* Converta para string */
            string formatada = idade.ToString("D3");
            string idadeFormatada; /* Converta com 3 dígitos (025) */

            // TODO: Exiba todos os resultados
        }
    }
}
