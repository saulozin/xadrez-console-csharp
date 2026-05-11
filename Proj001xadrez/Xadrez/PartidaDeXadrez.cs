using System;
using Proj001xadrez.TabXadrez;

namespace Proj001xadrez.Xadrez
{
    internal class PartidaDeXadrez
    {
        public int Turno { get; private set; }
        public Tabuleiro Tab { get; private set; }
        public Cor JogadorAtual {  get; private set; }
        public bool Terminada { get; private set; }

        public PartidaDeXadrez()
        {
            Tab = new Tabuleiro(8, 8);
            Turno = 1;
            JogadorAtual = Cor.Branca;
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

        public void RealizaJogada(Posicao origem, Posicao destino)
        {
            ExecutaMovimento(origem, destino);
            Turno++;
            _mudaJogador();
        }

        public void ValidarPosicaoDeOrigem(Posicao pos)
        {
            if (Tab.Peca(pos) == null)
            {
                throw new TabuleiroException("Não existe peça na posição de origem escolhida!");
            }

            if(JogadorAtual != Tab.Peca(pos).Cor)
            {
                throw new TabuleiroException("A peça de origem escolhida pertence ao adversário!");
            }

            if (!Tab.Peca(pos).ExistemMovimentosPossiveis())
            {
                throw new TabuleiroException("Não há movimentos possíveis para a peça de origem escolhida!");
            }
        }

        public void ValidarPosicaoDeDestino(Posicao origem, Posicao destino)
        {
            if (!Tab.Peca(origem).PodeMoverPara(destino))
            {
                throw new TabuleiroException("Posição de destino inválida!");
            }
        }

        private void _mudaJogador()
        {
            if (JogadorAtual == Cor.Branca)
            {
                JogadorAtual = Cor.Preta;
            }
            else
            {
                JogadorAtual = Cor.Branca;
            }          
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
