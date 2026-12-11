using tabuleiro;

namespace xadrez
{
    internal class Dama : Peca
    {
        public Dama(Tabuleiro tab, Cor cor) : base(tab, cor)
        {
        }

        public override string ToString()
        {
            return "D";
        }

        public override bool[,] MovimentosPossiveis()
        {
            bool[,] mat = new bool[Tab.Linhas, Tab.Colunas];

            Posicao pos = new Posicao(0, 0);

            //ACIMA
            pos = new Posicao(PosicaoPeca.Linha - 1, PosicaoPeca.Coluna);
            while (Tab.PosicaoValida(pos) && PodeMover(pos))
            {
                mat[pos.Linha, pos.Coluna] = true;
                if (Tab.Peca(pos) != null && Tab.Peca(pos).CorPeca != CorPeca)
                {
                    break;
                }
                pos = pos with { Linha = pos.Linha - 1 };
            }
            //ABAIXO
            pos = new Posicao(PosicaoPeca.Linha + 1, PosicaoPeca.Coluna);
            while (Tab.PosicaoValida(pos) && PodeMover(pos))
            {
                mat[pos.Linha, pos.Coluna] = true;
                if (Tab.Peca(pos) != null && Tab.Peca(pos).CorPeca != CorPeca)
                {
                    break;
                }
                pos = pos with { Linha = pos.Linha + 1 };
            }
            //DIREITA
            pos = new Posicao(PosicaoPeca.Linha, PosicaoPeca.Coluna + 1);
            while (Tab.PosicaoValida(pos) && PodeMover(pos))
            {
                mat[pos.Linha, pos.Coluna] = true;
                if (Tab.Peca(pos) != null && Tab.Peca(pos).CorPeca != CorPeca)
                {
                    break;
                }
                pos = pos with { Coluna = pos.Coluna + 1 };
            }
            //ESQUERDA
            pos = new Posicao(PosicaoPeca.Linha, PosicaoPeca.Coluna - 1);
            while (Tab.PosicaoValida(pos) && PodeMover(pos))
            {
                mat[pos.Linha, pos.Coluna] = true;
                if (Tab.Peca(pos) != null && Tab.Peca(pos).CorPeca != CorPeca)
                {
                    break;
                }
                pos = pos with { Coluna = pos.Coluna - 1 };
            }
            //NO
            pos = new Posicao(PosicaoPeca.Linha - 1, PosicaoPeca.Coluna - 1);
            while (Tab.PosicaoValida(pos) && PodeMover(pos))
            {
                mat[pos.Linha, pos.Coluna] = true;
                if (Tab.Peca(pos) != null && Tab.Peca(pos).CorPeca != CorPeca)
                {
                    break;
                }
                pos = new Posicao(pos.Linha - 1, pos.Coluna - 1);
            }
            //NE
            pos = new Posicao(PosicaoPeca.Linha - 1, PosicaoPeca.Coluna + 1);
            while (Tab.PosicaoValida(pos) && PodeMover(pos))
            {
                mat[pos.Linha, pos.Coluna] = true;
                if (Tab.Peca(pos) != null && Tab.Peca(pos).CorPeca != CorPeca)
                {
                    break;
                }
                pos = new Posicao(pos.Linha - 1, pos.Coluna + 1);
            }
            //SE
            pos = new Posicao(PosicaoPeca.Linha + 1, PosicaoPeca.Coluna + 1);
            while (Tab.PosicaoValida(pos) && PodeMover(pos))
            {
                mat[pos.Linha, pos.Coluna] = true;
                if (Tab.Peca(pos) != null && Tab.Peca(pos).CorPeca != CorPeca)
                {
                    break;
                }
                pos = new Posicao(pos.Linha + 1, pos.Coluna + 1);
            }
            //SO
            pos = new Posicao(PosicaoPeca.Linha + 1, PosicaoPeca.Coluna - 1);
            while (Tab.PosicaoValida(pos) && PodeMover(pos))
            {
                mat[pos.Linha, pos.Coluna] = true;
                if (Tab.Peca(pos) != null && Tab.Peca(pos).CorPeca != CorPeca)
                {
                    break;
                }
                pos = new Posicao(pos.Linha + 1, pos.Coluna - 1);
            }

            return mat;
        }

        private bool PodeMover(Posicao pos)
        {
            Peca p = Tab.Peca(pos);
            return p == null || p.CorPeca != CorPeca;
        }
    }
}
