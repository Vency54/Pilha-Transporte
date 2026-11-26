
using System;

namespace Transporte
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Transporte sistema = new Transporte();

            int opcao = -1;

            while (opcao != 0)
            {
                Console.WriteLine("\n========== TRANSPORTE ==========");
                Console.WriteLine("0 - Finalizar");
                Console.WriteLine("1 - Cadastrar veículo");
                Console.WriteLine("2 - Cadastrar garagem");
                Console.WriteLine("3 - Iniciar jornada");
                Console.WriteLine("4 - Encerrar jornada");
                Console.WriteLine("5 - Liberar viagem");
                Console.WriteLine("6 - Listar veículos na garagem");
                Console.WriteLine("7 - Quantidade de viagens");
                Console.WriteLine("8 - Listar viagens");
                Console.WriteLine("9 - Quantidade de passageiros");
                Console.WriteLine("================================");

                Console.Write("Opção: ");

                if (!int.TryParse(Console.ReadLine(), out opcao))
                {
                    Console.WriteLine("Opção inválida.");
                    opcao = -1;
                    continue;
                }

                switch (opcao)
                {
                    case 0:
                        Console.WriteLine("Sistema finalizado.");
                        break;

                    case 1:
                        Console.Write("Número do veículo: ");
                        if (!int.TryParse(Console.ReadLine(), out int numero))
                        {
                            Console.WriteLine("Número inválido.");
                            break;
                        }

                        Console.Write("Capacidade: ");
                        if (!int.TryParse(Console.ReadLine(), out int capacidade))
                        {
                            Console.WriteLine("Capacidade inválida.");
                            break;
                        }

                        sistema.CadastrarVeiculo(numero, capacidade);
                        break;

                    case 2:
                        Console.Write("Nome da garagem: ");
                        sistema.CadastrarGaragem(Console.ReadLine());
                        break;

                    case 3:
                        sistema.IniciarJornada();
                        break;

                    case 4:
                        sistema.EncerrarJornada();
                        break;

                    case 5:
                        Console.Write("Origem: ");
                        string origem = Console.ReadLine();

                        Console.Write("Destino: ");
                        string destino = Console.ReadLine();

                        sistema.LiberarViagem(origem, destino);
                        break;

                    case 6:
                        Console.Write("Nome da garagem: ");
                        sistema.ListarVeiculos(Console.ReadLine());
                        break;

                    case 7:
                        Console.Write("Origem: ");
                        origem = Console.ReadLine();

                        Console.Write("Destino: ");
                        destino = Console.ReadLine();

                        Console.WriteLine("Quantidade: " +
                            sistema.QuantidadeViagens(origem, destino));
                        break;

                    case 8:
                        Console.Write("Origem: ");
                        origem = Console.ReadLine();

                        Console.Write("Destino: ");
                        destino = Console.ReadLine();

                        sistema.ListarViagens(origem, destino);
                        break;

                    case 9:
                        Console.Write("Origem: ");
                        origem = Console.ReadLine();

                        Console.Write("Destino: ");
                        destino = Console.ReadLine();

                        Console.WriteLine("Passageiros transportados: " +
                            sistema.QuantidadePassageiros(origem, destino));
                        break;

                    default:
                        Console.WriteLine("Opção inexistente.");
                        break;
                }
            }
        }
    }
}
