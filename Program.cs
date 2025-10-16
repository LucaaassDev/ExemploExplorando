using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Threading.Channels;
using ExemploExplorando;
using ExemploExplorando.Models;


class Program
{
    static void Main(string[] args)
    {
        bool menuAberto = true;

        while (menuAberto)
        {

            Console.Clear();
            ExibirMenu();

            string opcao = Console.ReadLine();

            switch (opcao)
            {
                case "1":
                    ExemplosPOO();
                    break;

                case "2":
                    SistemaCursos();
                    break;

                case "3":
                    ExemplosManipulacaoString();
                    break;

                case "4":
                    ExemplosTratamentoExcecoes();
                    break;

                case "0":
                    menuAberto = false;
                    Console.Clear();
                    Console.WriteLine("╔════════════════════════════════════════════════════════╗");
                    Console.WriteLine("║          👋 Obrigado por usar o sistema!              ║");
                    Console.WriteLine("╚════════════════════════════════════════════════════════╝");
                    break;

                default:
                    Console.WriteLine("\n❌ Opção inválida! Pressione qualquer tecla para tentar novamente...");
                    Console.ReadKey();
                    break;
            }
        }
    }
    static void ExibirMenu()
    {
        Console.WriteLine("╔════════════════════════════════════════════════════════╗");
        Console.WriteLine("║        📚 MENU PRINCIPAL - EXPLORANDO C#              ║ ");
        Console.WriteLine("╚════════════════════════════════════════════════════════╝");
        Console.WriteLine();
        Console.WriteLine("  [1] 🏗️  Programação Orientada a Objetos (POO)");
        Console.WriteLine("  [2] 📖 Sistema de Cursos e Alunos");
        Console.WriteLine("  [3] ✍️  Manipulação de Strings");
        Console.WriteLine("  [4] ⚠️  Tratamento de Exceções");
        Console.WriteLine("  [0] 🚪 Sair");
        Console.WriteLine();
        Console.Write("  ➤ Escolha uma opção: ");
    }

    static void ExemplosPOO()
    {
        Console.Clear();
        Console.WriteLine("╔════════════════════════════════════════════════════════╗");
        Console.WriteLine("║     🏗️  PROGRAMAÇÃO ORIENTADA A OBJETOS (POO)         ║");
        Console.WriteLine("╚════════════════════════════════════════════════════════╝\n");

        // Utilizando Construtores em C# 
        POO userRegister1 = new POO("Lucas", 20);
        userRegister1.userApresent();

        Console.WriteLine();

        Carro showCar = new Carro("Honda", "Civic G10", 2017);
        showCar.carroInfo();

        Console.WriteLine("\n✅ Exemplos de POO finalizados!");
        Console.WriteLine("Pressione qualquer tecla para voltar ao menu...");
        Console.ReadKey();
    }
    static void SistemaCursos()
    {
        Console.Clear();
        Console.WriteLine("╔════════════════════════════════════════════════════════╗");
        Console.WriteLine("║               SISTEMA DE CURSOS E ALUNOS               ║");
        Console.WriteLine("╚════════════════════════════════════════════════════════╝\n");

        Curso SistemaCursos = new Curso();

        // Método Adicionar Aluno 

        Pessoa aluno1 = new Pessoa();
        aluno1.NameUser = "Lucas";
        aluno1.Sobrenome = "Franco";
        aluno1.YearUser = 21;
        SistemaCursos.AdicionarAluno(aluno1);

        Pessoa aluno2 = new Pessoa();
        aluno2.NameUser = "Maria";
        aluno2.Sobrenome = "Silva";
        aluno2.YearUser = 19;
        SistemaCursos.AdicionarAluno(aluno2);

        Pessoa aluno3 = new Pessoa();
        aluno3.NameUser = "Pedro";
        aluno3.Sobrenome = "Santos";
        aluno3.YearUser = 22;
        SistemaCursos.AdicionarAluno(aluno3);

        Pessoa aluno4 = new Pessoa();
        aluno4.NameUser = "Ana";
        aluno4.Sobrenome = "Costa";
        aluno4.YearUser = 20;
        SistemaCursos.AdicionarAluno(aluno4);

        Pessoa aluno5 = new Pessoa();
        aluno5.NameUser = "Carlos";
        aluno5.Sobrenome = "Oliveira";
        aluno5.YearUser = 23;
        SistemaCursos.AdicionarAluno(aluno5);

        // Método Listar Alunos
        SistemaCursos.ListarAlunos();



        //Método Remover Alunos 
        Console.WriteLine("\n╔════════════════════════════════════════════════════════╗");
        Console.WriteLine("║                    REMOVER ALUNO                       ║");
        Console.WriteLine("╚════════════════════════════════════════════════════════╝");
        Console.Write("\nDigite o nome completo do aluno que deseja remover: ");
        string nomeRemover = Console.ReadLine()?.ToUpper(); // Converte para maiúsculas

        Pessoa alunoRemover = SistemaCursos.Alunos.FirstOrDefault(a => a.NomeCompleto == nomeRemover);

        if (alunoRemover != null)
        {
            SistemaCursos.RemoverAluno(alunoRemover);
            Console.WriteLine($"✅ {alunoRemover.NomeCompleto} removido com sucesso!");
        }
        else
        {
            Console.WriteLine($"❌ Aluno '{nomeRemover}' não encontrado na lista.");
        }



        Console.WriteLine("\n╔════════════════════════════════════════════════════════╗");
        Console.WriteLine("║                  LISTA ATUALIZADA                       ║");
        Console.WriteLine("╚════════════════════════════════════════════════════════╝");
        SistemaCursos.ListarAlunos();

        Console.WriteLine("\n✅ Sistema de cursos finalizado!");
        Console.WriteLine("Pressione qualquer tecla para voltar ao menu...");
        Console.ReadKey();
    }

    static void ExemplosManipulacaoString()
    {
        ManipulationString manipulacao = new ManipulationString();
        bool menuStringAberto = true;

        while (menuStringAberto)
        {
            Console.Clear();
            Console.WriteLine("╔════════════════════════════════════════════════════════╗");
            Console.WriteLine("║                MANIPULAÇÃO DE STRINGS                  ║");
            Console.WriteLine("╚════════════════════════════════════════════════════════╝\n");
            Console.WriteLine("  [1] 🔗 Concatenação de Strings");
            Console.WriteLine("  [2] ✍️  Exercícios de Concatenação");
            Console.WriteLine("  [3] 💰 Manipulação de Valores Monetários");
            Console.WriteLine("  [4] 💵 Exercícios de Valores Monetários");
            Console.WriteLine("  [0] 🔙 Voltar ao Menu Principal");
            Console.WriteLine();
            Console.Write("  ➤ Escolha uma opção: ");

            string opcao = Console.ReadLine();

            switch (opcao)
            {
                case "1":
                    Console.Clear();
                    Console.WriteLine("╔════════════════════════════════════════════════════════╗");
                    Console.WriteLine("║            🔗 CONCATENAÇÃO DE STRINGS                  ║");
                    Console.WriteLine("╚════════════════════════════════════════════════════════╝\n");
                    manipulacao.concatenandoString();
                    Console.WriteLine("\n✅ Exemplos finalizados!");
                    Console.WriteLine("Pressione qualquer tecla para voltar...");
                    Console.ReadKey();
                    break;

                case "2":
                    Console.Clear();
                    Console.WriteLine("╔════════════════════════════════════════════════════════╗");
                    Console.WriteLine("║         ✍️  EXERCÍCIOS DE CONCATENAÇÃO                 ║");
                    Console.WriteLine("╚════════════════════════════════════════════════════════╝\n");
                    manipulacao.exercicioConcatenandoStrings();
                    Console.WriteLine("\n✅ Exercícios finalizados!");
                    Console.WriteLine("Pressione qualquer tecla para voltar...");
                    Console.ReadKey();
                    break;

                case "3":
                    Console.Clear();
                    Console.WriteLine("╔════════════════════════════════════════════════════════╗");
                    Console.WriteLine("║        💰 MANIPULAÇÃO DE VALORES MONETÁRIOS            ║");
                    Console.WriteLine("╚════════════════════════════════════════════════════════╝\n");
                    manipulacao.ManipulandoValoresMonetarios();
                    Console.WriteLine("\n✅ Exemplos finalizados!");
                    Console.WriteLine("Pressione qualquer tecla para voltar...");
                    Console.ReadKey();
                    break;

                case "4":
                    Console.Clear();
                    Console.WriteLine("╔════════════════════════════════════════════════════════╗");
                    Console.WriteLine("║       💵 EXERCÍCIOS DE VALORES MONETÁRIOS              ║");
                    Console.WriteLine("╚════════════════════════════════════════════════════════╝\n");
                    manipulacao.ExerciciosManipulandoValoresMonetarios();
                    Console.WriteLine("\n✅ Exercícios finalizados!");
                    Console.WriteLine("Pressione qualquer tecla para voltar...");
                    Console.ReadKey();
                    break;

                case "0":
                    menuStringAberto = false;
                    Console.WriteLine("\n🔙 Voltando ao menu principal...");
                    System.Threading.Thread.Sleep(1000);
                    break;

                default:
                    Console.WriteLine("\n❌ Opção inválida! Pressione qualquer tecla para tentar novamente...");
                    Console.ReadKey();
                    break;
            }
        }
    }
    static void ExemplosTratamentoExcecoes()
    {
        ExercicioExcecoes excecoes = new ExercicioExcecoes();
        bool menuExcecoesAberto = true;

        while (menuExcecoesAberto)
        {
            Console.Clear();
            Console.WriteLine("╔════════════════════════════════════════════════════════╗");
            Console.WriteLine("║               TRATAMENTO DE EXCEÇÕES                   ║");
            Console.WriteLine("╚════════════════════════════════════════════════════════╝\n");
            Console.WriteLine("  [1] 🛡️  Validação de Idade (Try/Catch/Finally)");
            Console.WriteLine("  [2] 🧮 Calculadora Segura");
            Console.WriteLine("  [3] 📚 Guia de Exceções em C#");
            Console.WriteLine("  [0] 🔙 Voltar ao Menu Principal");
            Console.WriteLine();
            Console.Write("  ➤ Escolha uma opção: ");

            string opcao = Console.ReadLine();

            switch (opcao)
            {
                case "1":
                    Console.Clear();
                    Console.WriteLine("╔════════════════════════════════════════════════════════╗");
                    Console.WriteLine("║        🛡️  VALIDAÇÃO DE IDADE COM EXCEÇÕES            ║");
                    Console.WriteLine("╚════════════════════════════════════════════════════════╝\n");
                    excecoes.ValidarIdade();
                    Console.WriteLine("\n✅ Validação finalizada!");
                    Console.WriteLine("Pressione qualquer tecla para voltar...");
                    Console.ReadKey();
                    break;

                case "2":
                    Console.Clear();
                    Console.WriteLine("╔════════════════════════════════════════════════════════╗");
                    Console.WriteLine("║              🧮 CALCULADORA SEGURA                     ║");
                    Console.WriteLine("╚════════════════════════════════════════════════════════╝\n");
                    excecoes.CalculadoraSegura();
                    Console.WriteLine("\n✅ Cálculo finalizado!");
                    Console.WriteLine("Pressione qualquer tecla para voltar...");
                    Console.ReadKey();
                    break;

                case "3":
                    Console.Clear();
                    Console.WriteLine("╔════════════════════════════════════════════════════════╗");
                    Console.WriteLine("║            📚 GUIA DE EXCEÇÕES EM C#                   ║");
                    Console.WriteLine("╚════════════════════════════════════════════════════════╝\n");
                    
                    Console.WriteLine("🔢 EXCEÇÕES DE CONVERSÃO:");
                    Console.WriteLine("   • FormatException → Não consegue converter texto para número");
                    Console.WriteLine("   • OverflowException → Número muito grande/pequeno");
                    Console.WriteLine("   • InvalidCastException → Conversão inválida entre tipos\n");
                    
                    Console.WriteLine("🧮 EXCEÇÕES MATEMÁTICAS:");
                    Console.WriteLine("   • DivideByZeroException → Divisão por zero");
                    Console.WriteLine("   • ArithmeticException → Operações matemáticas inválidas\n");
                    
                    Console.WriteLine("📝 EXCEÇÕES DE DADOS:");
                    Console.WriteLine("   • ArgumentException → Argumento inválido");
                    Console.WriteLine("   • ArgumentNullException → Argumento nulo");
                    Console.WriteLine("   • IndexOutOfRangeException → Índice fora do limite\n");
                    
                    Console.WriteLine("💾 EXCEÇÕES DE SISTEMA:");
                    Console.WriteLine("   • FileNotFoundException → Arquivo não encontrado");
                    Console.WriteLine("   • DirectoryNotFoundException → Pasta não encontrada");
                    Console.WriteLine("   • UnauthorizedAccessException → Sem permissão\n");
                    
                    Console.WriteLine("🌐 EXCEÇÕES GENÉRICAS:");
                    Console.WriteLine("   • Exception → A 'mãe' de todas as exceções");
                    Console.WriteLine("   • SystemException → Exceções do sistema");
                    Console.WriteLine("   • ApplicationException → Exceções da aplicação\n");
                    
                    Console.WriteLine("⚠️  DICA: Sempre use exceções ESPECÍFICAS primeiro!");
                    Console.WriteLine("    Use exceções genéricas por último!\n");
                    
                    Console.WriteLine("✅ Guia exibido com sucesso!");
                    Console.WriteLine("Pressione qualquer tecla para voltar...");
                    Console.ReadKey();
                    break;

                case "0":
                    menuExcecoesAberto = false;
                    Console.WriteLine("\n🔙 Voltando ao menu principal...");
                    System.Threading.Thread.Sleep(1000);
                    break;

                default:
                    Console.WriteLine("\n❌ Opção inválida! Pressione qualquer tecla para tentar novamente...");
                    Console.ReadKey();
                    break;
            }
        }
    }
}