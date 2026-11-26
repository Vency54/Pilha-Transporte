
using System.Collections.Generic;

namespace Transporte
{
    public class Garagem
    {
        public string Nome { get; private set; }

        private Stack<Veiculo> veiculos;

        public Garagem(string nome)
        {
            Nome = nome;
            veiculos = new Stack<Veiculo>();
        }

        public void Estacionar(Veiculo veiculo)
        {
            veiculos.Push(veiculo);
        }

        public Veiculo RetirarVeiculo()
        {
            if (veiculos.Count == 0)
                return null;

            return veiculos.Pop();
        }

        public Veiculo ConsultarTopo()
        {
            if (veiculos.Count == 0)
                return null;

            return veiculos.Peek();
        }

        public int QuantidadeVeiculos()
        {
            return veiculos.Count;
        }

        public bool EstaVazia()
        {
            return veiculos.Count == 0;
        }

        public IEnumerable<Veiculo> ListarVeiculos()
        {
            return veiculos;
        }

        public int CalcularPotencialTransporte()
        {
            int total = 0;

            foreach (Veiculo veiculo in veiculos)
            {
                total += veiculo.Capacidade;
            }

            return total;
        }

        public override string ToString()
        {
            return $"{Nome} - {QuantidadeVeiculos()} veículos";
        }
    }
}
