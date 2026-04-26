using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tarefa2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string nome, genero;
            int idade;

        
            Console.Write("Nome: ");
            nome = Console.ReadLine();

            while (nome == "" || nome.Length > 60)
            {
                Console.Write("Nome inválido. Introduza novamente: ");
                nome = Console.ReadLine();
            }

            Console.Write("Idade: ");
            while (!int.TryParse(Console.ReadLine(), out idade) || idade < 0 || idade > 130)
            {
                Console.Write("Idade inválida. Introduza novamente: ");
            }

            while (idade < 0 || idade > 130)
            {
                Console.Write("Idade inválida. Introduza novamente: ");
                idade = int.Parse(Console.ReadLine());
            }

            Console.Write("Género (m/f) ou Enter: ");
            genero = Console.ReadLine();

            while (genero != "m" && genero != "f" && genero != "")
            {
                Console.Write("Valor inválido. Introduza m, f ou Enter: ");
                genero = Console.ReadLine();
            }


            if (genero == "m")
            {
                Console.WriteLine("Caro " + nome + ", tem " + idade + " anos.");
            }
            else if (genero == "f")
            {
                Console.WriteLine("Cara " + nome + ", tem " + idade + " anos.");
            }
            else
            {
                Console.WriteLine("Caro/a " + nome + ", tem " + idade + " anos.");
            }

        }
    }
}
