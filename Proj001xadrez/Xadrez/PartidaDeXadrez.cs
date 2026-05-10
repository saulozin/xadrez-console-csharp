using System;
using Proj001xadrez.TabXadrez;

namespace Proj001xadrez.Xadrez
{
    internal class PartidaDeXadrez
    {
        private int _turno;
        public Tabuleiro Tab { get; private set; }
        private Cor _jogadorAtual;
        public bool Terminada { get; private set; }

        public PartidaDeXadrez()
        {
            Tab = new Tabuleiro(8, 8);
            _turno = 1;
            _jogadorAtual = Cor.Branca;
            Terminada = false;
            InserirPecas();
        }

        public void ExecutaMovimento(Posicao origem, Posicao destino)
        {
            Peca p = Tab.RemoverPeca(origem);
            p.IncrementarQteMovimentos();
            Peca pecaCapturada = Tab.RemoverPeca(destino);
            Tab.InserirPeca(p, destino);
        }

        private void InserirPecas()
        {
            try
            {
                Tab.InserirPeca(new Tower(Tab, Cor.Preta), new PosicaoXadrez('a', 8).ToPosicao());
                Tab.InserirPeca(new Bishop(Tab, Cor.Preta), new PosicaoXadrez('b', 8).ToPosicao());
                Tab.InserirPeca(new Horse(Tab, Cor.Preta), new PosicaoXadrez('c', 8).ToPosicao());
                Tab.InserirPeca(new King(Tab, Cor.Preta), new PosicaoXadrez('d', 8).ToPosicao());
                Tab.InserirPeca(new Queen(Tab, Cor.Preta), new PosicaoXadrez('e', 8).ToPosicao());
                Tab.InserirPeca(new Horse(Tab, Cor.Preta), new PosicaoXadrez('f', 8).ToPosicao());
                Tab.InserirPeca(new Bishop(Tab, Cor.Preta), new PosicaoXadrez('g', 8).ToPosicao());
                Tab.InserirPeca(new Tower(Tab, Cor.Preta), new PosicaoXadrez('h', 8).ToPosicao());

                for (char i = 'a'; i <= 'h'; i++)
                {
                    Tab.InserirPeca(new Pawn(Tab, Cor.Preta), new PosicaoXadrez(i, 7).ToPosicao());
                }

                Tab.InserirPeca(new Tower(Tab, Cor.Branca), new PosicaoXadrez('a', 1).ToPosicao());
                Tab.InserirPeca(new Bishop(Tab, Cor.Branca), new PosicaoXadrez('b', 1).ToPosicao());
                Tab.InserirPeca(new Horse(Tab, Cor.Branca), new PosicaoXadrez('c', 1).ToPosicao());
                Tab.InserirPeca(new Queen(Tab, Cor.Branca), new PosicaoXadrez('d', 1).ToPosicao());
                Tab.InserirPeca(new King(Tab, Cor.Branca), new PosicaoXadrez('e', 1).ToPosicao());
                Tab.InserirPeca(new Horse(Tab, Cor.Branca), new PosicaoXadrez('f', 1).ToPosicao());
                Tab.InserirPeca(new Bishop(Tab, Cor.Branca), new PosicaoXadrez('g', 1).ToPosicao());
                Tab.InserirPeca(new Tower(Tab, Cor.Branca), new PosicaoXadrez('h', 1).ToPosicao());

                for (char i = 'a'; i <= 'h'; i++)
                {
                    Tab.InserirPeca(new Pawn(Tab, Cor.Branca), new PosicaoXadrez(i, 2).ToPosicao());
                }

                Display.ImprimirTabuleiro(Tab);
            }
            catch (TabuleiroException err)
            {
                Console.WriteLine(err.Message);
            }
        }
    }
}
