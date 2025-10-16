using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

namespace ExemploExplorando.Models
{
    public class Curso
    {
        public string Nome { get; set; }
        public List<Pessoa> Alunos { get; set; } = new List<Pessoa>();

        public void AdicionarAluno(Pessoa aluno)
        {
            Alunos.Add(aluno);
        }

        public int AlunosMatriculados()
        {
            int quantidade = Alunos.Count();
            return quantidade;
        }
        public void RemoverAluno(Pessoa aluno)
        {
            Alunos.Remove(aluno);
        }
        public void ListarAlunos()
        {
            Console.WriteLine("Lista de Pessoas");
            Console.WriteLine();

            if (Alunos.Count == 0)
            {
                Console.WriteLine("Nenhum aluno cadastrado.");
            }
            else
            {
                string nomes = string.Join(", ", Alunos.Select(a => a.NomeCompleto));
                Console.WriteLine($"Alunos do curso de: {Nome}: {nomes}");
            }
    
        }
    }
}