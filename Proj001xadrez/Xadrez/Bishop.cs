using Proj001xadrez.TabXadrez;
using System;

namespace Proj001xadrez.Xadrez
{
    internal class Bishop : Peca
    {
        public Bishop(Tabuleiro tabuleiro, Cor cor)
            : base(tabuleiro, cor)
        {

        }

        public override bool[,] MovimentosPossiveis()
        {
            throw new NotImplementedException();
        }

        public override string ToString()
        {
            return "B";
        }
    }
}
