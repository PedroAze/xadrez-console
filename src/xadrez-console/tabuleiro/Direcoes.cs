namespace tabuleiro
{
    static class Direcoes
    {
        public static readonly (int Linha, int Coluna)[] Retas =
        {
            (-1, 0), (1, 0), (0, 1), (0, -1)
        };

        public static readonly (int Linha, int Coluna)[] Diagonais =
        {
            (-1, -1), (-1, 1), (1, 1), (1, -1)
        };

        public static readonly (int Linha, int Coluna)[] Todas = Retas.Concat(Diagonais).ToArray();
    }
}
