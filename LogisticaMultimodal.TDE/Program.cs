using System;
using LogisticaMultimodal.TDE.Domain.Interfaces;
using LogisticaMultimodal.TDE.Infrastructure.Repositories;
using LogisticaMultimodal.TDE.Factories.Base;
using LogisticaMultimodal.TDE.Factories.Implementations;
using LogisticaMultimodal.TDE.Services;

namespace LogisticaMultimodal.TDE
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            // DIP - Dependency Inversion: Injeção manual de dependência
            IFreteRepository repo = new MemoryFreteRepository();
            LogisticaService service = new LogisticaService(repo);

            bool sair = false;
            while (!sair)
            {
                Console.Clear();
                Console.WriteLine("====================================================");
                Console.WriteLine("   TDE: SISTEMA DE LOGÍSTICA (SOLID + FACTORY)      ");
                Console.WriteLine("====================================================\n");
                Console.WriteLine("1. Novo Frete Terrestre");
                Console.WriteLine("2. Novo Frete Marítimo");
                Console.WriteLine("3. Novo Frete Aéreo");
                Console.WriteLine("4. Listar Todos os Fretes");
                Console.WriteLine("5. Sair");
                Console.Write("\nEscolha uma opção: ");

                // Correção: Garantindo que 'opcao' nunca seja nula
                string opcao = Console.ReadLine() ?? string.Empty;

                switch (opcao)
                {
                    case "1":
                    case "2":
                    case "3":
                        ProcessarNovoFrete(service, opcao);
                        break;
                    case "4":
                        ListarFretes(repo);
                        break;
                    case "5":
                        sair = true;
                        break;
                    default:
                        Console.WriteLine("Opção inválida! Pressione Enter para tentar novamente.");
                        Console.ReadLine();
                        break;
                }
            }
        }

        static void ProcessarNovoFrete(LogisticaService service, string tipo)
        {
            Console.Clear();
            Console.WriteLine("--- Cadastro de Novo Frete ---");

            Console.Write("Origem: ");
            // Correção: Garantindo que 'origem' nunca seja nula
            string origem = Console.ReadLine() ?? string.Empty;

            Console.Write("Destino: ");
            // Correção: Garantindo que 'destino' nunca seja nula
            string destino = Console.ReadLine() ?? string.Empty;

            Console.Write("Peso (kg): ");
            string inputPeso = Console.ReadLine() ?? "0";
            if (!double.TryParse(inputPeso, out double peso))
            {
                Console.WriteLine("Peso inválido! Pressione Enter.");
                Console.ReadLine();
                return;
            }

            LogisticaFactory? factory = tipo switch
            {
                "1" => new LogisticaTerrestre(),
                "2" => new LogisticaMaritima(),
                "3" => new LogisticaAerea(),
                _ => null
            };

            if (factory != null)
            {
                service.ExecutarSolicitacao(factory, origem, destino, peso);
            }

            Console.WriteLine("\nPressione Enter para voltar ao menu...");
            Console.ReadLine();
        }

        static void ListarFretes(IFreteRepository repo)
        {
            Console.Clear();
            Console.WriteLine("--- Relatório de Fretes ---");

            var fretes = repo.ListarTodos();
            foreach (var f in fretes)
            {
                // Usando Substring com segurança ou ID completo
                string displayId = f.Id.ToString().Length >= 8 ? f.Id.ToString().Substring(0, 8) : f.Id.ToString();
                Console.WriteLine($"ID: {displayId} | {f.TipoTransporte} | De: {f.Origem} -> {f.Destino} | Valor: {f.ValorCalculado:C2}");
            }

            Console.WriteLine("\nPressione Enter para voltar ao menu...");
            Console.ReadLine();
        }
    }
}
