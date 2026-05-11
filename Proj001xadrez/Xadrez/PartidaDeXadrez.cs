using System;
using System.Collections.Generic;
using Proj001xadrez.TabXadrez;

namespace Proj001xadrez.Xadrez
{
    internal class PartidaDeXadrez
    {
        public int Turno { get; private set; }
        public Tabuleiro Tab { get; private set; }
        public Cor JogadorAtual { get; private set; }
        public bool Terminada { get; private set; }
        public bool Xeque {  get; private set; }

        private HashSet<Peca> _pecas;
        private HashSet<Peca> _capturadas;

        public PartidaDeXadrez()
        {
            Tab = new Tabuleiro(8, 8);
            Turno = 1;
            JogadorAtual = Cor.Branca;
            Terminada = false;
            Xeque = false;
            _pecas = new HashSet<Peca>();
            _capturadas = new HashSet<Peca>();
            InserirPecas();
        }

        public Peca ExecutaMovimento(Posicao origem, Posicao destino)
        {
            Peca p = Tab.RemoverPeca(origem);
            p.IncrementarQteMovimentos();
            Peca pecaCapturada = Tab.RemoverPeca(destino);
            Tab.InserirPeca(p, destino);
            if (pecaCapturada != null)
            {
                _capturadas.Add(pecaCapturada);
            }

            // #Jogada especial roque pequeno
            if (p is King && destino.Coluna == origem.Coluna + 2)
            {
                Posicao origemT = new Posicao(origem.Linha, origem.Coluna + 3);
                Posicao destinoT = new Posicao(origem.Linha, origem.Coluna + 1);
                Peca T = Tab.RemoverPeca(origemT);
                T.IncrementarQteMovimentos();
                Tab.InserirPeca(T, destinoT);
            }

            // #Jogada especial roque grande
            if (p is King && destino.Coluna == origem.Coluna - 2)
            {
                Posicao origemT = new Posicao(origem.Linha, origem.Coluna - 4);
                Posicao destinoT = new Posicao(origem.Linha, origem.Coluna - 1);
                Peca T = Tab.RemoverPeca(origemT);
                T.IncrementarQteMovimentos();
                Tab.InserirPeca(T, destinoT);
            }

            return pecaCapturada;
        }

        public void DesfazMovimento(Posicao origem, Posicao destino, Peca pecaCapturada)
        {
            Peca p = Tab.RemoverPeca(destino);
            p.DecrementarQteMovimentos();
            if (pecaCapturada != null)
            {
                Tab.InserirPeca(pecaCapturada, destino);
                _capturadas.Remove(pecaCapturada);
            }

            Tab.InserirPeca(p, origem);

            // #Jogada especial roque pequeno
            if (p is King && destino.Coluna == origem.Coluna + 2)
            {
                Posicao origemT = new Posicao(origem.Linha, origem.Coluna + 3);
                Posicao destinoT = new Posicao(origem.Linha, origem.Coluna + 1);
                Peca T = Tab.RemoverPeca(destinoT);
                T.DecrementarQteMovimentos();
                Tab.InserirPeca(T, origemT);
            }

            // #Jogada especial roque grande
            if (p is King && destino.Coluna == origem.Coluna - 2)
            {
                Posicao origemT = new Posicao(origem.Linha, origem.Coluna - 4);
                Posicao destinoT = new Posicao(origem.Linha, origem.Coluna - 1);
                Peca T = Tab.RemoverPeca(destinoT);
                T.DecrementarQteMovimentos();
                Tab.InserirPeca(T, origemT);
            }
        }

        public void RealizaJogada(Posicao origem, Posicao destino)
        {
            Peca pecaCapturada = ExecutaMovimento(origem, destino);

            if (EstaEmXeque(JogadorAtual))
            {
                DesfazMovimento(origem, destino, pecaCapturada);
                throw new TabuleiroException("Você não pode se colocar em Xeque!");
            }

            if (EstaEmXeque(_adversaria(JogadorAtual)))
            {
                Xeque = true;
            }
            else
            {
                Xeque = false;
            }

            if (TesteXequemate(_adversaria(JogadorAtual)))
            {
                Terminada = true;
            }
            else
            {
                Turno++;
                _mudaJogador();
            }
        }

        public void ValidarPosicaoDeOrigem(Posicao pos)
        {
            if (Tab.Peca(pos) == null)
            {
                throw new TabuleiroException("Não existe peça na posição de origem escolhida!");
            }

            if (JogadorAtual != Tab.Peca(pos).Cor)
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
            if (!Tab.Peca(origem).MovimentoPossivel(destino))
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

        public HashSet<Peca> PecasCapturadas(Cor cor)
        {
            HashSet<Peca> aux = new HashSet<Peca>();
            foreach(Peca x in _capturadas)
            {
                if (x.Cor == cor)
                {
                    aux.Add(x);
                }
            }

            return aux;
        }

        public HashSet<Peca> PecasEmJogo(Cor cor)
        {
            HashSet<Peca> aux = new HashSet<Peca>();
            foreach (Peca x in _pecas)
            {
                if (x.Cor == cor)
                {
                    aux.Add(x);
                }
            }
            aux.ExceptWith(PecasCapturadas(cor));
            return aux;
        }

        private Cor _adversaria(Cor cor)
        {
            if (cor == Cor.Branca)
            {
                return Cor.Preta;
            }

            return Cor.Branca;
        }

        private Peca _king(Cor cor)
        {
            foreach (Peca item in PecasEmJogo(cor))
            {
                if (item is King)
                {
                    return item; 
                }
            }

            return null;
        }

        public bool EstaEmXeque(Cor cor)
        {
            Peca k = _king(cor);
            if (k == null)
            {
                throw new TabuleiroException("Não há King da cor " + cor + " no tabuleiro!");
            }

            foreach(Peca item in PecasEmJogo(_adversaria(cor)))
            {
                bool[,] mat = item.MovimentosPossiveis();
                if (mat[k.Posicao.Linha, k.Posicao.Coluna])
                {
                    return true;
                }
            }

            return false;
        }

        public bool TesteXequemate(Cor cor)
        {
            if (!EstaEmXeque(cor))
            {
                return false;
            }

            foreach(Peca item in PecasEmJogo(cor))
            {
                bool[,] mat = item.MovimentosPossiveis();
                for (int i = 0; i < Tab.Linhas; i++)
                {
                    for (int j = 0; j < Tab.Colunas; j++)
                    {
                        if (mat[i, j])
                        {
                            Posicao origem = item.Posicao;
                            Posicao destino = new Posicao(i, j);
                            Peca pecaCapturada = ExecutaMovimento(origem, destino);
                            bool testeXeque = EstaEmXeque(cor);
                            DesfazMovimento(origem, destino, pecaCapturada);
                            if (!testeXeque)
                            {
                                return false;
                            }
                        }
                    }
                }
            }

            return true;
        }

        public void InserirNovaPeca(char coluna, int linha, Peca peca)
        {
            Tab.InserirPeca(peca, new PosicaoXadrez(coluna, linha).ToPosicao());
            _pecas.Add(peca);
        }

        private void InserirPecas()
        {
            InserirNovaPeca('a', 1, new Tower(Tab, Cor.Branca));
            InserirNovaPeca('b', 1, new Horse(Tab, Cor.Branca));
            InserirNovaPeca('c', 1, new Bishop(Tab, Cor.Branca));
            InserirNovaPeca('d', 1, new Queen(Tab, Cor.Branca));
            InserirNovaPeca('e', 1, new King(Tab, Cor.Branca, this));
            InserirNovaPeca('f', 1, new Bishop(Tab, Cor.Branca));
            InserirNovaPeca('g', 1, new Horse(Tab, Cor.Branca));
            InserirNovaPeca('h', 1, new Tower(Tab, Cor.Branca));

            InserirNovaPeca('a', 8, new Tower(Tab, Cor.Preta));
            InserirNovaPeca('b', 8, new Horse(Tab, Cor.Preta));
            InserirNovaPeca('c', 8, new Bishop(Tab, Cor.Preta));
            InserirNovaPeca('d', 8, new Queen(Tab, Cor.Preta));
            InserirNovaPeca('e', 8, new King(Tab, Cor.Preta, this));
            InserirNovaPeca('f', 8, new Bishop(Tab, Cor.Preta));
            InserirNovaPeca('g', 8, new Horse(Tab, Cor.Preta));
            InserirNovaPeca('h', 8, new Tower(Tab, Cor.Preta));

            for (char i = 'a'; i <= 'h'; i++)
            {
                InserirNovaPeca(i, 2, new Pawn(Tab, Cor.Branca));
                InserirNovaPeca(i, 7, new Pawn(Tab, Cor.Preta));
            }

        }
    }
}
