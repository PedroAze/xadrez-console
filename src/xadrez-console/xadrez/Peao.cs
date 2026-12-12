using tabuleiro;

namespace xadrez
{
    internal class Peao : Peca
    {
        private static readonly int[] Lados = { -1, 1 };

        private readonly PartidaDeXadrez _partida;

        public Peao(Tabuleiro tab, Cor cor, PartidaDeXadrez partida) : base(tab, cor)
        {
            _partida = partida;
        }

        private int Sentido => CorPeca == Cor.Branca ? -1 : 1;

        private int LinhaDoEnPassant => CorPeca == Cor.Branca ? 3 : 4;

        public override string ToString()
        {
            return "P";
        }

        public override bool[,] MovimentosPossiveis()
        {
            bool[,] mat = new bool[Tab.Linhas, Tab.Colunas];
            MarcarAvancos(mat);
            MarcarCapturas(mat);
            MarcarEnPassant(mat);
            return mat;
        }

        public override bool[,] CasasAtacadas()
        {
            bool[,] mat = new bool[Tab.Linhas, Tab.Colunas];
            foreach (int lado in Lados)
            {
                Posicao diagonal = Diagonal(lado);
                if (Tab.PosicaoValida(diagonal))
                {
                    mat[diagonal.Linha, diagonal.Coluna] = true;
                }
            }
            return mat;
        }

        private void MarcarAvancos(bool[,] mat)
        {
            Posicao umaCasa = Frente(1);
            if (!Tab.PosicaoValida(umaCasa) || !Livre(umaCasa))
            {
                return;
            }
            mat[umaCasa.Linha, umaCasa.Coluna] = true;

            Posicao duasCasas = Frente(2);
            if (QteMovimentos == 0 && Tab.PosicaoValida(duasCasas) && Livre(duasCasas))
            {
                mat[duasCasas.Linha, duasCasas.Coluna] = true;
            }
        }

        private void MarcarCapturas(bool[,] mat)
        {
            foreach (int lado in Lados)
            {
                Posicao diagonal = Diagonal(lado);
                if (Tab.PosicaoValida(diagonal) && ExisteInimigo(diagonal))
                {
                    mat[diagonal.Linha, diagonal.Coluna] = true;
                }
            }
        }

        private void MarcarEnPassant(bool[,] mat)
        {
            if (PosicaoNoTabuleiro.Linha != LinhaDoEnPassant)
            {
                return;
            }
            foreach (int lado in Lados)
            {
                Posicao vizinho = new Posicao(PosicaoNoTabuleiro.Linha, PosicaoNoTabuleiro.Coluna + lado);
                if (Tab.PosicaoValida(vizinho) && ExisteInimigo(vizinho) && Tab.Peca(vizinho) == _partida.VulneravelEnPassant)
                {
                    Posicao diagonal = Diagonal(lado);
                    mat[diagonal.Linha, diagonal.Coluna] = true;
                }
            }
        }

        private Posicao Frente(int casas)
        {
            return new Posicao(PosicaoNoTabuleiro.Linha + Sentido * casas, PosicaoNoTabuleiro.Coluna);
        }

        private Posicao Diagonal(int lado)
        {
            return new Posicao(PosicaoNoTabuleiro.Linha + Sentido, PosicaoNoTabuleiro.Coluna + lado);
        }

        private bool Livre(Posicao pos)
        {
            return Tab.Peca(pos) == null;
        }

        private bool ExisteInimigo(Posicao pos)
        {
            Peca? p = Tab.Peca(pos);
            return p != null && p.CorPeca != CorPeca;
        }
    }
}
