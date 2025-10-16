using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Linq;
using System.Net.Http.Headers;
using System.Threading.Tasks;

namespace ExemploExplorando.Models
{
    public class Pessoa
    {
        private string _nameUser;
        public string NameUser
        {
            get => _nameUser.ToUpper();

            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("O nome não pode ser nulo.");
                }
                _nameUser = value;
            }
        }
        public string Sobrenome { get; set; }
        public string NomeCompleto => $"{NameUser} {Sobrenome}".ToUpper();
       
        private int _yearUser;
        public int YearUser
        {
            get
            {
                return _yearUser;
            }

            set
            {
                if (value <= 0)
                {
                    throw new ArgumentException("O valor deve ser maior que zero.");
                }
                _yearUser = value;
            }
        }

        public void apresentarUsuario()
        {
            Console.WriteLine($"Nome: {NomeCompleto}, Idade: {YearUser}");
        }
    }

}