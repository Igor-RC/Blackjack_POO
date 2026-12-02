using System;
using System.Collections.Generic;

namespace Jogo21
{
    // participante do jogo: guarda a mao de cartas e calcula os pontos
    internal class Jogador
    {
        public const int Limite = 21;

        // encapsulamento: somente a propria classe altera a lista
        private readonly List<Carta> mao = new List<Carta>();

        public int Pontos
        {
            get { return CalcularPontos(mao); }
        }

        public bool Estourou
        {
            get { return Pontos > Limite; }
        }

        public void ReceberCarta(Carta carta)
        {
            if (carta is null)
            {
                throw new ArgumentNullException(nameof(carta));
            }

            mao.Add(carta);
        }

        // devolve as cartas da mão em uma lista somente para leitura
        public IReadOnlyList<Carta> ObterCartas()
        {
            return mao.AsReadOnly();
        }

        // soma as cartas contando cada AS como 1. depois, se houver um AS
        // e não ultrapassar 21, um deles passa a valer 11 (soma mais 10)
        protected static int CalcularPontos(IEnumerable<Carta> cartas)
        {
            int total = 0;
            bool temAs = false;

            foreach (Carta carta in cartas)
            {
                total += ValorDaCarta(carta);

                if (carta.getValor() == "A")
                {
                    temAs = true;
                }
            }

            if (temAs && total + 10 <= Limite)
            {
                total += 10;
            }

            return total;
        }

        private static int ValorDaCarta(Carta carta)
        {
            switch (carta.getValor())
            {
                case "A":
                    return 1;
                case "J":
                case "Q":
                case "K":
                    return 10;
                default:
                    return int.Parse(carta.getValor());
            }
        }
    }
}
