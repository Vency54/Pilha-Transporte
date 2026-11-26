
using System;
using System.Collections.Generic;
using System.Linq;

namespace Transporte
{
    public class Transporte
    {
        private List<Veiculo> veiculos;
        private List<Garagem> garagens;
        private List<Viagem> viagens;
        private bool jornadaIniciada;

        public Transporte()
        {
            veiculos = new List<Veiculo>();
            garagens = new List<Garagem>();
            viagens = new List<Viagem>();
            jornadaIniciada = false;

            CadastrarVeiculoInicial();
            CadastrarGaragensIniciais();
        }

        private void CadastrarVeiculoInicial()
        {
            for (int i = 1; i <= 8; i++)
            {
                veiculos.Add(new Veiculo(i, 15));
            }
        }

        private void CadastrarGaragensIniciais()
        {
            garagens.Add(new Garagem("Congonhas"));
            garagens.Add(new Garagem("Guarulhos"));
        }

        public void CadastrarVeiculo(int numero, int capacidade)
        {
            if (jornadaIniciada)
            {
                Console.WriteLine("Encerre a jornada antes de cadastrar.");
                return;
            }

            if (veiculos.Any(v => v.Numero == numero))
            {
                Console.WriteLine("Já existe um veículo com esse número.");
                return;
            }

            if (numero <= 0 || capacidade <= 0)
            {
                Console.WriteLine("Número e capacidade devem ser positivos.");
                return;
            }

            veiculos.Add(new Veiculo(numero, capacidade));

            Console.WriteLine("Veículo cadastrado com sucesso!");
        }

        public void CadastrarGaragem(string nome)
        {
            if (jornadaIniciada)
            {
                Console.WriteLine("Encerre a jornada antes de cadastrar.");
                return;
            }

            if (string.IsNullOrWhiteSpace(nome))
            {
                Console.WriteLine("Nome inválido.");
                return;
            }

            if (garagens.Any(g => g.Nome.Equals(nome,
                StringComparison.OrdinalIgnoreCase)))
            {
                Console.WriteLine("Essa garagem já está cadastrada.");
                return;
            }

            garagens.Add(new Garagem(nome));

            Console.WriteLine("Garagem cadastrada com sucesso!");
        }

        public void IniciarJornada()
        {
            if (jornadaIniciada)
            {
                Console.WriteLine("A jornada já está iniciada.");
                return;
            }

            if (garagens.Count < 2)
            {
                Console.WriteLine("São necessárias pelo menos duas garagens.");
                return;
            }

            foreach (Garagem garagem in garagens)
            {
                if (!garagem.EstaVazia())
                {
                    Console.WriteLine("Existem veículos nas garagens. Encerre a jornada anterior.");
                    return;
                }
            }

            viagens.Clear();

            foreach (Veiculo veiculo in veiculos)
            {
                veiculo.LimparPassageiros();
            }

            for (int i = 0; i < veiculos.Count; i++)
            {
                garagens[i % garagens.Count].Estacionar(veiculos[i]);
            }

            jornadaIniciada = true;

            Console.WriteLine("Jornada iniciada com sucesso!");
        }


        public void EncerrarJornada()
        {
            if (!jornadaIniciada)
            {
                Console.WriteLine("Não existe jornada em andamento.");
                return;
            }

            Console.WriteLine("\n===== RELATÓRIO DA JORNADA =====");

            foreach (Veiculo veiculo in veiculos)
            {
                Console.WriteLine(
                    $"Veículo {veiculo.Numero}: " +
                    $"{veiculo.TotalPassageiros} passageiros");
            }

            foreach (Garagem garagem in garagens)
            {
                while (!garagem.EstaVazia())
                {
                    garagem.RetirarVeiculo();
                }
            }

            viagens.Clear();

            foreach (Veiculo veiculo in veiculos)
            {
                veiculo.LimparPassageiros();
            }

            jornadaIniciada = false;

            Console.WriteLine("Jornada encerrada!");
        }


        public void LiberarViagem(string nomeOrigem, string nomeDestino)
        {
            if (!jornadaIniciada)
            {
                Console.WriteLine("Inicie a jornada primeiro.");
                return;
            }

            Garagem origem = garagens.FirstOrDefault(g =>
                g.Nome.Equals(nomeOrigem, StringComparison.OrdinalIgnoreCase));

            Garagem destino = garagens.FirstOrDefault(g =>
                g.Nome.Equals(nomeDestino, StringComparison.OrdinalIgnoreCase));

            if (origem == null || destino == null)
            {
                Console.WriteLine("Garagem não encontrada.");
                return;
            }

            if (origem == destino)
            {
                Console.WriteLine("Origem e destino devem ser diferentes.");
                return;
            }

            if (origem.EstaVazia())
            {
                Console.WriteLine("A garagem de origem está vazia.");
                return;
            }

            Veiculo veiculo = origem.ConsultarTopo();

            int passageiros = veiculo.Capacidade;

            origem.RetirarVeiculo();

            veiculo.AdicionarPassageiros(passageiros);

            Viagem viagem = new Viagem(
                origem, destino, veiculo, passageiros);

            viagens.Add(viagem);

            destino.Estacionar(veiculo);

            Console.WriteLine("Viagem liberada com sucesso!");
            Console.WriteLine(viagem);
        }

        public void ListarVeiculos(string nomeGaragem)
        {
            Garagem garagem = garagens.FirstOrDefault(g =>
                g.Nome.Equals(nomeGaragem, StringComparison.OrdinalIgnoreCase));

            if (garagem == null)
            {
                Console.WriteLine("Garagem não encontrada.");
                return;
            }

            Console.WriteLine($"\nGaragem: {garagem.Nome}");

            Console.WriteLine(
                $"Quantidade de veículos: {garagem.QuantidadeVeiculos()}");

            int capacidadeTotal = 0;

            foreach (Veiculo veiculo in garagem.ListarVeiculos())
            {
                Console.WriteLine($"Van {veiculo.Numero} - Capacidade: {veiculo.Capacidade}");
                capacidadeTotal += veiculo.Capacidade;
            }

            Console.WriteLine($"Potencial de transporte: {capacidadeTotal} passageiros.");
        }

        public int QuantidadeViagens(string origem, string destino)
        {
            return viagens.Count(v =>
                v.Origem.Nome.Equals(origem, StringComparison.OrdinalIgnoreCase) &&
                v.Destino.Nome.Equals(destino, StringComparison.OrdinalIgnoreCase));
        }

        public void ListarViagens(string origem, string destino)
        {
            var resultado = viagens.Where(v =>
                v.Origem.Nome.Equals(origem, StringComparison.OrdinalIgnoreCase) &&
                v.Destino.Nome.Equals(destino, StringComparison.OrdinalIgnoreCase));

            foreach (Viagem viagem in resultado)
            {
                Console.WriteLine(viagem);
            }

            if (!resultado.Any())
            {
                Console.WriteLine("Nenhuma viagem encontrada.");
            }
        }

        public int QuantidadePassageiros(string origem, string destino)
        {
            return viagens
                .Where(v =>
                    v.Origem.Nome.Equals(origem, StringComparison.OrdinalIgnoreCase) &&
                    v.Destino.Nome.Equals(destino, StringComparison.OrdinalIgnoreCase))
                .Sum(v => v.Passageiros);
        }

        public void ListarGaragens()
        {
            for (int i = 0; i < garagens.Count; i++)
            {
                Console.WriteLine($"{i + 1} - {garagens[i].Nome}");
            }
        }

        public bool JornadaIniciada()
        {
            return jornadaIniciada;
        }
    }
}
