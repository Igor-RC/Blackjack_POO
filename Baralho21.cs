using System;

namespace Jogo21
{
    // baralho de 52 cartas do jogo de 21
    internal class Baralho21 : Baralho
    {
        public Baralho21()
        {
            // o construtor da classe Baralho ja montou as cartas
            embaralha();
        }

        public int CartasRestantes
        {
            get { return cartas.Length; }
        }

        // retira e devolve a carta do topo do baralho
        public Carta PegarCarta()
        {
            if (cartas.Length == 0)
            {
                throw new InvalidOperationException("Não há mais cartas no baralho.");
            }

            Carta topo = cartas[cartas.Length - 1];

            Carta[] restantes = new Carta[cartas.Length - 1];
            Array.Copy(cartas, restantes, restantes.Length);

            setCartas(restantes);
            quantidadeDeCartas = restantes.Length;

            return topo;
        }
    }
}
