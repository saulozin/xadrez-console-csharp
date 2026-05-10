using System;
using Proj001xadrez.TabXadrez;
using Proj001xadrez.Xadrez;

namespace Proj001xadrez
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Tabuleiro tab = new Tabuleiro(8, 8);

                tab.InserirPeca(new Tower(tab, Cor.Preta), new Posicao(0, 0));
                tab.InserirPeca(new Tower(tab, Cor.Preta), new Posicao(0, 7));
                tab.InserirPeca(new King(tab, Cor.Preta), new Posicao(0, 3));
                tab.InserirPeca(new Queen(tab, Cor.Preta), new Posicao(0, 4));
                tab.InserirPeca(new Bishop(tab, Cor.Preta), new Posicao(0, 1));
                tab.InserirPeca(new Bishop(tab, Cor.Preta), new Posicao(0, 6));
                tab.InserirPeca(new Horse(tab, Cor.Preta), new Posicao(0, 2));
                tab.InserirPeca(new Horse(tab, Cor.Preta), new Posicao(0, 5));

                for (int i = 0; i < 8; i++)
                {
                    tab.InserirPeca(new Pawn(tab, Cor.Preta), new Posicao(1, i));
                }

                tab.InserirPeca(new Tower(tab, Cor.Branca), new Posicao(7, 0));
                tab.InserirPeca(new Tower(tab, Cor.Branca), new Posicao(7, 7));
                tab.InserirPeca(new Bishop(tab, Cor.Branca), new Posicao(7, 1));
                tab.InserirPeca(new Bishop(tab, Cor.Branca), new Posicao(7, 6));
                tab.InserirPeca(new Horse(tab, Cor.Branca), new Posicao(7, 2));
                tab.InserirPeca(new Horse(tab, Cor.Branca), new Posicao(7, 5));
                tab.InserirPeca(new Queen(tab, Cor.Branca), new Posicao(7, 3));
                tab.InserirPeca(new King(tab, Cor.Branca), new Posicao(7, 4));

                for (int i = 0; i < 8; i++)
                {
                    tab.InserirPeca(new Pawn(tab, Cor.Branca), new Posicao(6, i));
                }

                Display.ImprimirTabuleiro(tab);
            }
            catch(TabuleiroException err)
            {
                Console.WriteLine(err.Message);
            }

            Console.WriteLine();
        }
    }
}
