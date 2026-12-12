namespace tabuleiro
{
    abstract class Peca
    {
        public Posicao? PosicaoPeca { get; protected set; }
        public Posicao PosicaoNoTabuleiro => PosicaoPeca ?? throw new InvalidOperationException("A peça não está no tabuleiro.");
        public Cor CorPeca { get; protected set; }
        public int QteMovimentos { get; protected set; }
        public Tabuleiro Tab { get; protected set; }

        public Peca(Tabuleiro tab, Cor cor)
        {
            Tab = tab;
            CorPeca = cor;
            QteMovimentos = 0;
        }

        internal void DefinirPosicao(Posicao? pos)
        {
            PosicaoPeca = pos;
        }

        public void IncrementarQteMovimentos()
        {
            QteMovimentos++;
        }

        public void DecrementarQteMovimentos()
        {
            QteMovimentos--;
        }

        public bool ExisteMovimentosPossiveis()
        {
            bool[,] mat = MovimentosPossiveis();
            for (int i = 0; i < Tab.Linhas; i++)
            {
                for (int j = 0; j < Tab.Colunas; j++)
                {
                    if (mat[i, j])
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        public bool MovimentoPossivel(Posicao pos)
        {
            return MovimentosPossiveis()[pos.Linha, pos.Coluna];
        }

        public abstract bool[,] MovimentosPossiveis();

        // Casas que a peça ameaça, mesmo vazias. Para quase todas as peças,
        // é o mesmo que os movimentos possíveis; o peão e o rei sobrescrevem.
        public virtual bool[,] CasasAtacadas()
        {
            return MovimentosPossiveis();
        }

        protected bool[,] MovimentosDeslizando(IEnumerable<(int Linha, int Coluna)> direcoes)
        {
            bool[,] mat = new bool[Tab.Linhas, Tab.Colunas];
            foreach (var passo in direcoes)
            {
                MarcarCasasAteBloquear(mat, passo.Linha, passo.Coluna);
            }
            return mat;
        }

        protected bool[,] MovimentosDeUmPasso(IEnumerable<(int Linha, int Coluna)> passos)
        {
            bool[,] mat = new bool[Tab.Linhas, Tab.Colunas];
            foreach (var passo in passos)
            {
                Posicao pos = new Posicao(PosicaoNoTabuleiro.Linha + passo.Linha, PosicaoNoTabuleiro.Coluna + passo.Coluna);
                if (Tab.PosicaoValida(pos) && PodeMover(pos))
                {
                    mat[pos.Linha, pos.Coluna] = true;
                }
            }
            return mat;
        }

        private void MarcarCasasAteBloquear(bool[,] mat, int passoLinha, int passoColuna)
        {
            Posicao pos = new Posicao(PosicaoNoTabuleiro.Linha + passoLinha, PosicaoNoTabuleiro.Coluna + passoColuna);
            while (Tab.PosicaoValida(pos) && PodeMover(pos))
            {
                mat[pos.Linha, pos.Coluna] = true;
                if (Tab.ExistePeca(pos))
                {
                    break;
                }
                pos = new Posicao(pos.Linha + passoLinha, pos.Coluna + passoColuna);
            }
        }

        protected bool PodeMover(Posicao pos)
        {
            Peca? p = Tab.Peca(pos);
            return p == null || p.CorPeca != CorPeca;
        }
    }
}
