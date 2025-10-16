using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.PortableExecutable;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

namespace ExemploExplorando.Models
{
    public class POO
    {
        public string Nome { get; set; }
        public int Idade { get; set; }



        public POO(string nome, int idade)
        {
            Nome = nome;
            Idade = idade;
        }
        public void userApresent()
        {
            Console.WriteLine($"Olá, meu nome é {Nome} e tenho {Idade} anos ");
        }
    }

    
}