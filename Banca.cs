using System.Linq;

namespace Jogo21
{
    // a banca e um jogador que decide sozinho quando pedir cartas
    internal class Banca : Jogador
    {
        /// pontos da unica carta que fica a mostra durante a vez do jogador
        public int PontosVisiveis
        {
            get { return CalcularPontos(ObterCartas().Take(1)); }
        }

        public bool DevePedirCarta(int pontosDoJogador)
        {
            return Pontos < pontosDoJogador;
        }
    }
}
