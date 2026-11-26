
namespace Transporte
{
    public class Veiculo
    {
        public int Numero { get; private set; }
        public int Capacidade { get; private set; }
        public int TotalPassageiros { get; private set; }

        public Veiculo(int numero, int capacidade)
        {
            Numero = numero;
            Capacidade = capacidade;
            TotalPassageiros = 0;
        }

        public void AdicionarPassageiros(int quantidade)
        {
            TotalPassageiros += quantidade;
        }

        public void LimparPassageiros()
        {
            TotalPassageiros = 0;
        }

        public override string ToString()
        {
            return $"Van {Numero} | Capacidade: {Capacidade} | Passageiros transportados: {TotalPassageiros}";
        }
    }
}
