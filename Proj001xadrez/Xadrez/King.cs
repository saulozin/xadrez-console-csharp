using Proj001xadrez.TabXadrez;
using System;

namespace Proj001xadrez.Xadrez
{
    internal class King : Peca
    {
        public King(Tabuleiro tabuleiro, Cor cor)
            : base(tabuleiro, cor)
        {

        }

        public override string ToString()
        {
            return "K";
        }
    }
}
