namespace tabuleiro
{
    class Tabuleiro
    {
        public int Linhas { get; set; }
        public int Colunas { get; set; }
        private Peca?[,] _pecas;

        public Tabuleiro(int linhas, int colunas)
        {
            Linhas = linhas;
            Colunas = colunas;
            _pecas = new Peca[linhas, colunas];
        }

        public Peca? Peca(int linha, int coluna)
        {
            return _pecas[linha, coluna];
        }

        public Peca? Peca(Posicao pos)
        {
            return _pecas[pos.Linha, pos.Coluna];
        }

        public void ColocarPeca(Peca p, Posicao pos)
        {
            if (ExistePeca(pos))
            {
                throw new TabuleiroException("Já existe uma peça nessa posição!");
            }
            _pecas[pos.Linha, pos.Coluna] = p;
            p.DefinirPosicao(pos);
        }

        public Peca PecaExistente(Posicao pos)
        {
            return Peca(pos) ?? throw new TabuleiroException($"Não existe peça na posição {pos}!");
        }

        public Peca? RetirarPeca(Posicao pos)
        {
            Peca? peca = Peca(pos);
            if (peca == null)
            {
                return null;
            }
            peca.DefinirPosicao(null);
            _pecas[pos.Linha, pos.Coluna] = null;
            return peca;
        }

        public Peca RetirarPecaExistente(Posicao pos)
        {
            return RetirarPeca(pos) ?? throw new TabuleiroException($"Não existe peça na posição {pos}!");
        }

        public bool ExistePeca(Posicao pos)
        {
            ValidarPosicao(pos);
            return Peca(pos) != null;
        }

        public void ValidarPosicao(Posicao pos)
        {
            if (!PosicaoValida(pos))
            {
                throw new TabuleiroException("Posição inválida!");
            }
        }

        public bool PosicaoValida(Posicao pos)
        {
            if (pos.Linha < 0 || pos.Linha >= Linhas || pos.Coluna < 0 || pos.Coluna >= Colunas)
            {
                return false;
            }
            return true;
        }
    }
}
