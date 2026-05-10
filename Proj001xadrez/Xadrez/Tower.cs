using Proj001xadrez.TabXadrez;
using System;

namespace Proj001xadrez.Xadrez
{
    internal class Tower : Peca
    {
        public Tower(Tabuleiro tabuleiro, Cor cor)
            : base(tabuleiro, cor)
        {

        }

        public override string ToString()
        {
            return "T";
        }
    }
}
