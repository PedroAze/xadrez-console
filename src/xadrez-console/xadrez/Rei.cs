using tabuleiro;

namespace xadrez
{
    class Rei : Peca
    {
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

            // #JogadaEspecial roque
            if (QteMovimentos == 0 && !_partida.Xeque)
            {   //#JogadaEspecial roque pequeno
                Posicao posT1 = new Posicao(PosicaoPeca.Linha, PosicaoPeca.Coluna + 3);
                if (TesteTorreParaRoque(posT1))
                {
                    Posicao p1 = new Posicao(PosicaoPeca.Linha, PosicaoPeca.Coluna + 1);
                    Posicao p2 = new Posicao(PosicaoPeca.Linha, PosicaoPeca.Coluna + 2);
                    if (Tab.Peca(p1) == null && Tab.Peca(p2) == null && !_partida.CasaAtacadaPeloAdversario(p1, CorPeca))
                    {
                        mat[PosicaoPeca.Linha, PosicaoPeca.Coluna + 2] = true;
                    }
                }
                //#JogadaEspecial roque grande
                Posicao posT2 = new Posicao(PosicaoPeca.Linha, PosicaoPeca.Coluna - 4);
                if (TesteTorreParaRoque(posT2))
                {
                    Posicao p1 = new Posicao(PosicaoPeca.Linha, PosicaoPeca.Coluna - 1);
                    Posicao p2 = new Posicao(PosicaoPeca.Linha, PosicaoPeca.Coluna - 2);
                    Posicao p3 = new Posicao(PosicaoPeca.Linha, PosicaoPeca.Coluna - 3);

                    if (Tab.Peca(p1) == null && Tab.Peca(p2) == null && Tab.Peca(p3) == null && !_partida.CasaAtacadaPeloAdversario(p1, CorPeca))
                    {
                        mat[PosicaoPeca.Linha, PosicaoPeca.Coluna - 2] = true;
                    }
                }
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

        private bool TesteTorreParaRoque(Posicao pos)
        {
            Peca p = Tab.Peca(pos);
            return p != null && p is Torre && p.CorPeca == CorPeca && p.QteMovimentos == 0;
        }
    }
}
