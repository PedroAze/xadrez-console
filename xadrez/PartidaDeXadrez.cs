using System.Collections.Generic;
using tabuleiro;

namespace xadrez
{
    class PartidaDeXadrez
    {
        public Tabuleiro Tab { get; private set; }
        public int Turno { get; private set; }
        public Cor JogadorAtual { get; private set; }
        public bool Terminada { get; private set; }
        private HashSet<Peca> _pecas;
        private HashSet<Peca> _capturadas;
        public bool Xeque { get; private set; }
        public Peca VulneravelEnPassant { get; private set; }

        public PartidaDeXadrez()
        {
            Tab = new Tabuleiro(8, 8);
            Turno = 1;
            JogadorAtual = Cor.Branca;
            Terminada = false;
            Xeque = false;
            VulneravelEnPassant = null;
            _pecas = new HashSet<Peca>();
            _capturadas = new HashSet<Peca>();
            ColocarPecas();
        }

        public Peca ExecutaMovimento(Posicao origem, Posicao destino)
        {
            Peca p = Tab.RetirarPeca(origem);
            p.IncrementarQteMovimentos();
            Peca pecaCapturada = Tab.RetirarPeca(destino);
            Tab.ColocarPeca(p, destino);
            if (pecaCapturada != null)
            {
                _capturadas.Add(pecaCapturada);
            }

            if (p is Rei && destino.Coluna == origem.Coluna + 2)
            {
                ExecutarRoquePequeno(origem);
            }
            if (p is Rei && destino.Coluna == origem.Coluna - 2)
            {
                ExecutarRoqueGrande(origem);
            }
            if (p is Peao)
            {
                if (origem.Coluna != destino.Coluna && pecaCapturada == null)
                {
                    pecaCapturada = ExecutarEnPassant(p, destino);
                    _capturadas.Add(pecaCapturada);
                }
            }

            return pecaCapturada;
        }

        private void ExecutarRoquePequeno(Posicao origemRei)
        {
            Posicao origemTorre = new Posicao(origemRei.Linha, origemRei.Coluna + 3);
            Posicao destinoTorre = new Posicao(origemRei.Linha, origemRei.Coluna + 1);
            Peca torre = Tab.RetirarPeca(origemTorre);
            torre.IncrementarQteMovimentos();
            Tab.ColocarPeca(torre, destinoTorre);
        }

        private void ExecutarRoqueGrande(Posicao origemRei)
        {
            Posicao origemTorre = new Posicao(origemRei.Linha, origemRei.Coluna - 4);
            Posicao destinoTorre = new Posicao(origemRei.Linha, origemRei.Coluna - 1);
            Peca torre = Tab.RetirarPeca(origemTorre);
            torre.IncrementarQteMovimentos();
            Tab.ColocarPeca(torre, destinoTorre);
        }

        private Peca ExecutarEnPassant(Peca peao, Posicao destino)
        {
            Posicao posicaoPeaoCapturado;
            if (peao.CorPeca == Cor.Branca)
            {
                posicaoPeaoCapturado = new Posicao(destino.Linha + 1, destino.Coluna);
            }
            else
            {
                posicaoPeaoCapturado = new Posicao(destino.Linha - 1, destino.Coluna);
            }
            return Tab.RetirarPeca(posicaoPeaoCapturado);
        }

        public void DesfazMovimento(Posicao origem, Posicao destino, Peca pecaCapturada)
        {
            Peca p = Tab.RetirarPeca(destino);
            p.DecrementarQteMovimentos();
            if (pecaCapturada != null)
            {
                Tab.ColocarPeca(pecaCapturada, destino);
                _capturadas.Remove(pecaCapturada);
            }
            Tab.ColocarPeca(p, origem);

            if (p is Rei && destino.Coluna == origem.Coluna + 2)
            {
                DesfazerRoquePequeno(origem);
            }
            if (p is Rei && destino.Coluna == origem.Coluna - 2)
            {
                DesfazerRoqueGrande(origem);
            }
            if (p is Peao)
            {
                if (origem.Coluna != destino.Coluna && pecaCapturada == VulneravelEnPassant)
                {
                    DesfazerEnPassant(p, destino);
                }
            }
        }

        private void DesfazerRoquePequeno(Posicao origemRei)
        {
            Posicao origemTorre = new Posicao(origemRei.Linha, origemRei.Coluna + 3);
            Posicao destinoTorre = new Posicao(origemRei.Linha, origemRei.Coluna + 1);
            Peca torre = Tab.RetirarPeca(destinoTorre);
            torre.DecrementarQteMovimentos();
            Tab.ColocarPeca(torre, origemTorre);
        }

        private void DesfazerRoqueGrande(Posicao origemRei)
        {
            Posicao origemTorre = new Posicao(origemRei.Linha, origemRei.Coluna - 4);
            Posicao destinoTorre = new Posicao(origemRei.Linha, origemRei.Coluna - 1);
            Peca torre = Tab.RetirarPeca(destinoTorre);
            torre.DecrementarQteMovimentos();
            Tab.ColocarPeca(torre, origemTorre);
        }

        private void DesfazerEnPassant(Peca peaoQueCapturou, Posicao destino)
        {
            Peca peaoCapturado = Tab.RetirarPeca(destino);
            Posicao posicaoPeaoCapturado;
            if (peaoQueCapturou.CorPeca == Cor.Branca)
            {
                posicaoPeaoCapturado = new Posicao(3, destino.Coluna);
            }
            else
            {
                posicaoPeaoCapturado = new Posicao(4, destino.Coluna);
            }
            Tab.ColocarPeca(peaoCapturado, posicaoPeaoCapturado);
        }


        public void RealizaJogada(Posicao origem, Posicao destino)
        {
            Peca pecaCapturada = ExecutaMovimento(origem, destino);
            if (EstaEmXeque(JogadorAtual))
            {
                DesfazMovimento(origem, destino, pecaCapturada);
                throw new TabuleiroException("Você não pode se colocar em xeque!");
            }

            Peca p = Tab.Peca(destino);

            if (p is Peao)
            {
                if ((p.CorPeca == Cor.Branca && destino.Linha == 0) || (p.CorPeca == Cor.Preta && destino.Linha == 7))
                {
                    _pecas.Remove(p);
                    Peca dama = Promover(p, destino);
                    _pecas.Add(dama);
                }
            }

            if (EstaEmXeque(Adversaria(JogadorAtual)))
            {
                Xeque = true;
            }
            else
            {
                Xeque = false;
            }

            if (TesteXequemate(Adversaria(JogadorAtual)))
            {
                Terminada = true;
            }
            else
            {
                Turno++;
                MudaJogador();
            }

            // #JogadaEspecial en passant
            if (p is Peao && (destino.Linha == origem.Linha - 2 || destino.Linha == origem.Linha + 2))
            {
                VulneravelEnPassant = p;
            }
            else
            {
                VulneravelEnPassant = null;
            }
        }

        private Peca Promover(Peca peao, Posicao destino)
        {
            Tab.RetirarPeca(destino);
            Peca dama = new Dama(Tab, peao.CorPeca);
            Tab.ColocarPeca(dama, destino);
            return dama;
        }

        public void ValidarPosicaoDeOrigem(Posicao pos)
        {
            if (Tab.Peca(pos) == null)
            {
                throw new TabuleiroException("Não existe peça na posição de origem escolhida!");
            }
            if (JogadorAtual != Tab.Peca(pos).CorPeca)
            {
                throw new TabuleiroException("A peça de origem escolhida não é sua!");
            }
            if (!Tab.Peca(pos).ExisteMovimentosPossiveis())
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

        private void MudaJogador()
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
            foreach (Peca x in _capturadas)
            {
                if (x.CorPeca == cor)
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
                if (x.CorPeca == cor)
                {
                    aux.Add(x);
                }
            }
            aux.ExceptWith(PecasCapturadas(cor));
            return aux;
        }

        private Cor Adversaria(Cor cor)
        {
            if (cor == Cor.Branca)
            {
                return Cor.Preta;
            }
            else
            {
                return Cor.Branca;
            }

        }

        private Peca Rei(Cor cor)
        {
            foreach (Peca x in PecasEmJogo(cor))
            {
                if (x is Rei)
                {
                    return x;
                }
            }
            return null;
        }

        public bool EstaEmXeque(Cor cor)
        {
            Peca rei = Rei(cor);
            if (rei == null)
            {
                throw new TabuleiroException($"Não tem rei da cor {cor} no tabuleiro!");
            }
            foreach (Peca x in PecasEmJogo(Adversaria(cor)))
            {
                bool[,] mat = x.MovimentosPossiveis();
                if (mat[rei.PosicaoPeca.Linha, rei.PosicaoPeca.Coluna])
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
            foreach (Peca x in PecasEmJogo(cor))
            {
                bool[,] mat = x.MovimentosPossiveis();
                for (int i = 0; i < Tab.Linhas; i++)
                    for (int j = 0; j < Tab.Colunas; j++)
                        if (mat[i, j])
                        {
                            Posicao origem = x.PosicaoPeca;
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
            return true;

        }

        public void ColocarNovaPeca(char coluna, int linha, Peca peca)
        {
            Tab.ColocarPeca(peca, new PosicaoXadrez(coluna, linha).ToPosicao());
            _pecas.Add(peca);
        }

        private void ColocarPecas()
        {
            ColocarNovaPeca('a', 1, new Torre(Tab, Cor.Branca));
            ColocarNovaPeca('b', 1, new Cavalo(Tab, Cor.Branca));
            ColocarNovaPeca('c', 1, new Bispo(Tab, Cor.Branca));
            ColocarNovaPeca('d', 1, new Dama(Tab, Cor.Branca));
            ColocarNovaPeca('e', 1, new Rei(Tab, Cor.Branca, this));
            ColocarNovaPeca('f', 1, new Bispo(Tab, Cor.Branca));
            ColocarNovaPeca('g', 1, new Cavalo(Tab, Cor.Branca));
            ColocarNovaPeca('h', 1, new Torre(Tab, Cor.Branca));
            ColocarNovaPeca('a', 2, new Peao(Tab, Cor.Branca, this));
            ColocarNovaPeca('b', 2, new Peao(Tab, Cor.Branca, this));
            ColocarNovaPeca('c', 2, new Peao(Tab, Cor.Branca, this));
            ColocarNovaPeca('d', 2, new Peao(Tab, Cor.Branca, this));
            ColocarNovaPeca('e', 2, new Peao(Tab, Cor.Branca, this));
            ColocarNovaPeca('f', 2, new Peao(Tab, Cor.Branca, this));
            ColocarNovaPeca('g', 2, new Peao(Tab, Cor.Branca, this));
            ColocarNovaPeca('h', 2, new Peao(Tab, Cor.Branca, this));

            ColocarNovaPeca('a', 8, new Torre(Tab, Cor.Preta));
            ColocarNovaPeca('b', 8, new Cavalo(Tab, Cor.Preta));
            ColocarNovaPeca('c', 8, new Bispo(Tab, Cor.Preta));
            ColocarNovaPeca('d', 8, new Dama(Tab, Cor.Preta));
            ColocarNovaPeca('e', 8, new Rei(Tab, Cor.Preta, this));
            ColocarNovaPeca('f', 8, new Bispo(Tab, Cor.Preta));
            ColocarNovaPeca('g', 8, new Cavalo(Tab, Cor.Preta));
            ColocarNovaPeca('h', 8, new Torre(Tab, Cor.Preta));
            ColocarNovaPeca('a', 7, new Peao(Tab, Cor.Preta, this));
            ColocarNovaPeca('b', 7, new Peao(Tab, Cor.Preta, this));
            ColocarNovaPeca('c', 7, new Peao(Tab, Cor.Preta, this));
            ColocarNovaPeca('d', 7, new Peao(Tab, Cor.Preta, this));
            ColocarNovaPeca('e', 7, new Peao(Tab, Cor.Preta, this));
            ColocarNovaPeca('f', 7, new Peao(Tab, Cor.Preta, this));
            ColocarNovaPeca('g', 7, new Peao(Tab, Cor.Preta, this));
            ColocarNovaPeca('h', 7, new Peao(Tab, Cor.Preta, this));

        }

    }
}
