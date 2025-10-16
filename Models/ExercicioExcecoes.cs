using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

namespace ExemploExplorando.Models
{
    public class ExercicioExcecoes
    {
        /* 
        ========================================
        📚 GUIA DE EXCEÇÕES EM C# - ANOTAÇÕES
        ========================================
        
        🔢 EXCEÇÕES DE CONVERSÃO:
        - FormatException → Não consegue converter ("abc" para número)
        - OverflowException → Número muito grande/pequeno
        - InvalidCastException → Conversão inválida entre tipos
        
        🧮 EXCEÇÕES MATEMÁTICAS:
        - DivideByZeroException → Divisão por zero
        - ArithmeticException → Operações matemáticas inválidas
        
        📝 EXCEÇÕES DE DADOS:
        - ArgumentException → Argumento inválido
        - ArgumentNullException → Argumento nulo
        - IndexOutOfRangeException → Índice fora do limite (arrays/listas)
        
        💾 EXCEÇÕES DE SISTEMA:
        - FileNotFoundException → Arquivo não encontrado
        - DirectoryNotFoundException → Pasta não encontrada
        - UnauthorizedAccessException → Sem permissão
        
        🌐 EXCEÇÕES GENÉRICAS:
        - Exception → A "mãe" de todas as exceções
        - SystemException → Exceções do sistema
        - ApplicationException → Exceções da aplicação
        
        ⚠️ DICA: Sempre use exceções ESPECÍFICAS primeiro, genéricas por último!
        ========================================
        */
        public void ValidarIdade()
        {

            Console.WriteLine("=======================================");
            Console.WriteLine(" Validando idade com Try/Catch/Finally ");
            Console.WriteLine("=======================================");

            Console.Write("Digite sua idade: ");
            string entradaIdade = Console.ReadLine();

            try
            {
                int idadeUsuario = int.Parse(entradaIdade);

                if (idadeUsuario > 0 && idadeUsuario < 120)
                {
                    Console.WriteLine($"o usuário tem {idadeUsuario} anos. ");
                }
                else
                {
                    Console.WriteLine("A idade não pode ser menor que zero ou maior que 120.");
                }
            }
            catch (FormatException)
            {
                Console.WriteLine("[ERRO] Erro de conversão, válido apenas valores inteiros.");
            }
            catch (OverflowException)
            {
                Console.WriteLine("[ERRO] Valor muito grande. válido minimo 0, maximo 120.");
            }
            finally
            {
                Console.WriteLine("Processo de tratamento de erros finalizado.");
            }
        }
        public void CalculadoraSegura()
        {
            Console.WriteLine("======================================================");
            Console.WriteLine(" Criando uma Calculadora Segura com Try/Catch/Finally ");
            Console.WriteLine("======================================================");

            Console.Write("Digite um número para realizar a operação.");
            string entradaPrimeiroNumero = Console.ReadLine();
            Console.Write("Digite um segundo número para realizar a operação.");
            string entradaSegundoNumero = Console.ReadLine();
            Console.WriteLine($@"Insira a Operação: 
            1 - Adição (+)
            2 - Subtração (-)
            3 - Multiplicação (*)
            4 - Divisão (/)
            ");
            string valorOperacao = Console.ReadLine();

            try
            {
                int n1 = int.Parse(entradaPrimeiroNumero);
                int n2 = int.Parse(entradaSegundoNumero);
                int entradaOperacao = int.Parse(valorOperacao);



                switch (entradaOperacao)
                {
                    case 1:
                        Console.WriteLine($"Operação Selecionada: Adição");
                        Console.WriteLine($"{n1} + {n2} = {n1 + n2}");
                        break;


                    case 2:
                        Console.WriteLine($"Operação Selecionada: Subtração");
                        Console.WriteLine($"{n1} - {n2} = {n1 - n2}");
                        break;


                    case 3:
                        Console.WriteLine($"Operação Selecionada: Multiplicação ");
                        if ((long)n1 * n2 > int.MaxValue || (long)n1 * n2 < int.MinValue)
                        {
                            decimal resultado = (decimal)n1 * (decimal)n2;
                            Console.WriteLine($"Número extenso: {n1} * {n2} = {resultado:N0}");
                        }
                        else
                        {
                            Console.WriteLine($"{n1} * {n2} = {n1 * n2}");
                        }
                        break;


                    case 4:
                        Console.WriteLine($"Operação Selecionada: Divisão");
                        if (n2 == 0)
                        {
                            throw new DivideByZeroException();
                        }
                        decimal resultadoDivisao = (decimal)n1 / n2;
                        Console.WriteLine($"{n1} / {n2} = {resultadoDivisao:F2}");
                        break;


                    default:
                        Console.WriteLine("[ERRO] Valor de operação inválida.");
                        break;
                }

            }
            catch (FormatException)
            {
                Console.WriteLine("[ERRO] Para selecionar a operação. é valido apenas valores inteiros.");
            }
            catch (DivideByZeroException)
            {

                Console.WriteLine("[ERRO] Não é possivel fazer a divisão do zero.");
            }
            catch (OverflowException)
            {
                Console.WriteLine("Aviso: O número pode ser impreciso, resultados podem ser extensos!");
            }
            finally
            {
                Console.WriteLine("Processo de tratamento de erros finalizado.");
            }
        }
    }
}