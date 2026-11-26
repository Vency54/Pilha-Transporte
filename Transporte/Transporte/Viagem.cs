
namespace Transporte
{
    public class Viagem
    {
        public Garagem Origem { get; private set; }
        public Garagem Destino { get; private set; }
        public Veiculo Veiculo { get; private set; }
        public int Passageiros { get; private set; }

        public Viagem(Garagem origem, Garagem destino,
                      Veiculo veiculo, int passageiros)
        {
            Origem = origem;
            Destino = destino;
            Veiculo = veiculo;
            Passageiros = passageiros;
        }

        public override string ToString()
        {
            return $"Veículo: {Veiculo.Numero} | " +
                   $"Origem: {Origem.Nome} | " +
                   $"Destino: {Destino.Nome} | " +
                   $"Passageiros: {Passageiros}";
        }
    }
}
