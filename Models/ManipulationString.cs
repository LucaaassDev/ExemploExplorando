using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection.Metadata;
using System.Threading.Tasks;

namespace ExemploExplorando.Models
{
    public class ManipulationString
    {
        public void concatenandoString()
        {
            // Método básico 1 - Utilizando o operador +
            Console.WriteLine("Método básico - Utilizando o operador +");
            string nome = "Lucas";
            string sobrenome = "Franco";
            string nomeCompleto = nome + " " + sobrenome;
            Console.WriteLine(nomeCompleto);



            Console.WriteLine(); // Quebra de linha



            // Método básico 2 - Utilizando o método Concat da classe String
            Console.WriteLine("Método básico 2 - Utilizando o método Concat da classe String");
            string nome2 = "Felipe";
            string sobrenome2 = "Martins";
            string nomeCompleto2 = string.Concat(nome2, " ", sobrenome2);
            Console.WriteLine(nomeCompleto2);



            Console.WriteLine(); // Quebra de linha



            // Método básico 3 - Utilizando o método Join da classe String
            Console.WriteLine("Método básico 3 - Utilizando o método Join da classe String");
            string[] names = { "Lucas", "Franco" };
            string space = String.Join(" ", names);
            Console.WriteLine(space);



            Console.WriteLine(); // Quebra de linha
        }
        public void exercicioConcatenandoStrings()
        {
            // Exercicio 1 - Peça ao usuário seu nome e sobrenome, e mostre o nome completo concatenado.
            Console.WriteLine("Exercício 1 - Peça ao usuário seu nome e sobrenome, e mostre o nome completo concatenado.");

            Console.Write("Insira seu nome: ");
            string nome = Console.ReadLine();
            Console.Write("Insira seu sobrenome: ");
            string sobrenome = Console.ReadLine();


            if (string.IsNullOrEmpty(nome) && string.IsNullOrEmpty(sobrenome))
            {
                Console.WriteLine("Nome ou Sobrenome não pode ser vazio.");
            }
            else if (string.IsNullOrEmpty(nome))
            {
                Console.WriteLine("O nome não pode ser vázio.");
            }
            else if (string.IsNullOrEmpty(sobrenome))
            {
                Console.WriteLine("O sobrenome não pode ser vázio.");
            }
            else
            {
                string nomeCompleto = nome + " " + sobrenome;
                Console.WriteLine($"Nome completo: {nomeCompleto}");
            }


            Console.WriteLine();

            // Exercicio 2 - Mostre na tela concatenado, Estou estudando C# na Dio em 2025.

            Console.WriteLine("Exercicio 2 - Mostre na tela concatenado, Estou estudando C# na Dio em 2025.");
            string curso = "C#";
            string plataforma = "Dio";
            int ano = 2025;
            Console.WriteLine($"Estou estudando {curso} na {plataforma} em {ano}");




            Console.WriteLine();


            // Exercicio 3 - Peça ao usuário para digitar seu curso e ano de início. Imprima uma frase usando interpolação:

            Console.WriteLine("Exercicio 3 - Peça ao usuário para digitar seu curso e ano de início. Imprima uma frase usando interpolação:");
            Console.Write("Digite seu curso: ");
            string userCourse = Console.ReadLine();
            Console.Write("Digite seu ano de início: ");
            string userStartCourse = Console.ReadLine();
            Console.Write("Digite sua nota final: ");
            string finalGrade = Console.ReadLine();

            if (string.IsNullOrEmpty(userCourse))
            {
                Console.WriteLine("É necessário inserir o nome do curso.");
            }
            else if (!int.TryParse(userStartCourse, out int anoInicio))
            {
                Console.WriteLine("É necessário inserir um ano de início válido.");
            }
            else
            {
                string finalGradeInput = finalGrade.Replace('.', ',');
                decimal.TryParse(finalGradeInput, out decimal notaFinal);
                Console.WriteLine($"Estou estudando {userCourse} na Dio desde {anoInicio} e minha nota final é: {notaFinal:F2}");
            }
        }
        public void ManipulandoValoresMonetarios()
        {
            // Define a cultura para pt-BR
            System.Globalization.CultureInfo.DefaultThreadCurrentCulture = new System.Globalization.CultureInfo("pt-BR");

            // Formatação de valores monetários
            Console.WriteLine("Formatação de valores monetários");
            decimal preco = 1234.56m;
            Console.WriteLine(preco.ToString("C2"));

            //  "C" → moeda padrão
            // "C2" → moeda com 2 casas decimais
            // "C0" → moeda sem casas decimais

            Console.WriteLine(); // Quebra de linha


        }
        public void ExerciciosManipulandoValoresMonetarios()
        {
            // 1- Criar uma variável preco e exibir como moeda no formato pt-BR e en-US.
            decimal preco2 = 1234.57m;
            var culturaEnUs = new System.Globalization.CultureInfo("en-US");
            var culturaPtBr = new System.Globalization.CultureInfo("pt-BR");

            Console.WriteLine("Formato en-US: " + preco2.ToString("C2", culturaEnUs)); // Valor em dólar
            Console.WriteLine("Formato pt-BR: " + preco2.ToString("C2", culturaPtBr)); // Valor em Real

            // 2- Pedir ao usuário para digitar um valor e mostrar formatado como moeda.

            Console.Write("Insira o valor: ");
            string? valor = Console.ReadLine();

            if (!decimal.TryParse(valor, out decimal valorMoeda))
            {
                Console.WriteLine("Valor inválido.");
            }
            else
            {
                Console.WriteLine(valorMoeda.ToString("C"));
            }
        }
    }
}