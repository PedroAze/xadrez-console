using tabuleiro;

namespace xadrez
{
    internal class Cavalo : Peca
    {
        private static readonly (int Linha, int Coluna)[] SaltosEmL =
        {
            (-1, -2), (-2, -1), (-2, 1), (-1, 2),
            (1, 2), (2, 1), (2, -1), (1, -2)
        };

        public Cavalo(Tabuleiro tab, Cor cor) : base(tab, cor)
        {
        }

        public override string ToString()
        {
            return "C";
        }

        public override bool[,] MovimentosPossiveis()
        {
            return MovimentosDeUmPasso(SaltosEmL);
        }
    }
}
