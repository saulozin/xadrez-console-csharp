using Proj001xadrez.TabXadrez;
using System;

namespace Proj001xadrez.Xadrez
{
    internal class Horse : Peca
    {
        public Horse(Tabuleiro tabuleiro, Cor cor)
            : base(tabuleiro, cor)
        {

        }

        public override bool[,] MovimentosPossiveis()
        {
            throw new NotImplementedException();
        }

        public override string ToString()
        {
            return "H";
        }
    }
}
