using System;
using Proj001xadrez.TabXadrez;

namespace Proj001xadrez
{
    class Program
    {
        static void Main(string[] args)
        {
            Tabuleiro tab = new Tabuleiro(8, 8);

            Display.ImprimirTabuleiro(tab);

            Console.WriteLine();
        }
    }
}
