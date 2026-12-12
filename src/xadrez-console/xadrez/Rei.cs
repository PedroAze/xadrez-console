using tabuleiro;

namespace xadrez
{
    class Rei : Peca
    {
        private const int DistanciaDaTorreNoRoquePequeno = 3;
        private const int DistanciaDaTorreNoRoqueGrande = -4;

        private PartidaDeXadrez _partida;

        public Rei(Tabuleiro tab, Cor cor, PartidaDeXadrez partida) : base(tab, cor)
        {
            _partida = partida;
        }

        public override string ToString()
        {
            return "R";
        }

        public override bool[,] MovimentosPossiveis()
        {
            bool[,] mat = MovimentosAdjacentes();
            if (PodeFazerRoque(DistanciaDaTorreNoRoquePequeno))
            {
                mat[PosicaoNoTabuleiro.Linha, PosicaoNoTabuleiro.Coluna + 2] = true;
            }
            if (PodeFazerRoque(DistanciaDaTorreNoRoqueGrande))
            {
                mat[PosicaoNoTabuleiro.Linha, PosicaoNoTabuleiro.Coluna - 2] = true;
            }
            return mat;
        }

        public override bool[,] CasasAtacadas()
        {
            return MovimentosAdjacentes();
        }

        private bool[,] MovimentosAdjacentes()
        {
            return MovimentosDeUmPasso(Direcoes.Todas);
        }

        private bool PodeFazerRoque(int distanciaDaTorre)
        {
            if (QteMovimentos > 0 || _partida.Xeque)
            {
                return false;
            }
            Posicao casaDePassagem = NaMesmaLinha(Math.Sign(distanciaDaTorre));
            return TesteTorreParaRoque(NaMesmaLinha(distanciaDaTorre))
                && CasasAteATorreVazias(distanciaDaTorre)
                && !_partida.CasaAtacadaPeloAdversario(casaDePassagem, CorPeca);
        }

        private bool CasasAteATorreVazias(int distanciaDaTorre)
        {
            int sentido = Math.Sign(distanciaDaTorre);
            for (int distancia = sentido; distancia != distanciaDaTorre; distancia += sentido)
            {
                if (Tab.ExistePeca(NaMesmaLinha(distancia)))
                {
                    return false;
                }
            }
            return true;
        }

        private Posicao NaMesmaLinha(int distancia)
        {
            return new Posicao(PosicaoNoTabuleiro.Linha, PosicaoNoTabuleiro.Coluna + distancia);
        }

        private bool TesteTorreParaRoque(Posicao pos)
        {
            return Tab.Peca(pos) is Torre torre && torre.CorPeca == CorPeca && torre.QteMovimentos == 0;
        }
    }
}
