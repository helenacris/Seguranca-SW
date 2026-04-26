using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BCrypt.Net;


namespace Tarefa4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
            string password = "Ano_2026!"; 
            string salt = BCrypt.Net.BCrypt.GenerateSalt(12); 
            string saltedPassword = password + salt; 
            string hashedPassword = BCrypt.Net.BCrypt.HashPassword(saltedPassword); 

            Console.WriteLine("Password codificada: " + hashedPassword);

            Console.WriteLine("Salt: " + salt);


            string inputPassword = "Ano_2025!";
            string storedSalt = salt;            
            string storedHash = hashedPassword;  

            string saltedInputPassword = inputPassword + storedSalt; 


            if (BCrypt.Net.BCrypt.Verify(saltedInputPassword, storedHash))
            {

                Console.WriteLine("Login com sucesso!");

            }

            else
            {

                Console.WriteLine("Password inválida! Tenta novamente.");

            }
        }
    }
}





