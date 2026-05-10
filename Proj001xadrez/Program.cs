using System;
using Proj001xadrez.TabXadrez;

namespace Proj001xadrez
{
    class Program
    {
        static void Main(string[] args)
        {
            Tabuleiro tab1 = new Tabuleiro(8, 8);

            Console.WriteLine("Tabuleiro: " + tab1);
        }
    }
}
