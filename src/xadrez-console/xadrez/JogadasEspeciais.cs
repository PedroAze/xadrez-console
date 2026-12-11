using tabuleiro;

namespace xadrez
{
    internal class JogadasEspeciais
    {
        private readonly Tabuleiro _tab;

        public JogadasEspeciais(Tabuleiro tab)
        {
            _tab = tab;
        }

        public static bool EhRoque(Peca peca, Posicao origem, Posicao destino)
        {
            return peca is Rei && Math.Abs(destino.Coluna - origem.Coluna) == 2;
        }

        public static bool EhEnPassant(Peca peca, Posicao destino, Peca? vulneravel, Posicao? casaAlvo)
        {
            return peca is Peao
                && vulneravel != null
                && casaAlvo != null
                && peca.CorPeca != vulneravel.CorPeca
                && destino.Linha == casaAlvo.Linha
                && destino.Coluna == casaAlvo.Coluna;
        }

        public static Posicao CasaAlvoEnPassant(Posicao origemPeao, Posicao destinoPeao)
        {
            return new Posicao((origemPeao.Linha + destinoPeao.Linha) / 2, origemPeao.Coluna);
        }

        public void ExecutarRoque(Posicao origemRei, Posicao destinoRei)
        {
            var (origemTorre, destinoTorre) = PosicoesDaTorreNoRoque(origemRei, destinoRei);
            Peca torre = _tab.RetirarPeca(origemTorre);
            torre.IncrementarQteMovimentos();
            _tab.ColocarPeca(torre, destinoTorre);
        }

        public void DesfazerRoque(Posicao origemRei, Posicao destinoRei)
        {
            var (origemTorre, destinoTorre) = PosicoesDaTorreNoRoque(origemRei, destinoRei);
            Peca torre = _tab.RetirarPeca(destinoTorre);
            torre.DecrementarQteMovimentos();
            _tab.ColocarPeca(torre, origemTorre);
        }

        private (Posicao, Posicao) PosicoesDaTorreNoRoque(Posicao origemRei, Posicao destinoRei)
        {
            Posicao origemTorre, destinoTorre;

            if (destinoRei.Coluna > origemRei.Coluna)
            {
                origemTorre = new Posicao(origemRei.Linha, origemRei.Coluna + 3);
                destinoTorre = new Posicao(origemRei.Linha, origemRei.Coluna + 1);
            }
            else
            {
                origemTorre = new Posicao(origemRei.Linha, origemRei.Coluna - 4);
                destinoTorre = new Posicao(origemRei.Linha, origemRei.Coluna - 1);
            }

            return (origemTorre, destinoTorre);
        }

        public Peca ExecutarEnPassant(Peca peaoQueCapturou, Posicao destino)
        {
            Posicao posicaoPeaoCapturado = PosicaoDoPeaoCapturado(peaoQueCapturou, destino);
            return _tab.RetirarPeca(posicaoPeaoCapturado);
        }

        public void DesfazerEnPassant(Peca peaoQueCapturou, Posicao destino)
        {
            Peca peaoCapturado = _tab.RetirarPeca(destino);
            Posicao posicaoPeaoCapturado = PosicaoDoPeaoCapturado(peaoQueCapturou, destino);
            _tab.ColocarPeca(peaoCapturado, posicaoPeaoCapturado);
        }

        private Posicao PosicaoDoPeaoCapturado(Peca peaoQueCapturou, Posicao destino)
        {
            if (peaoQueCapturou.CorPeca == Cor.Branca)
            {
                return new Posicao(destino.Linha + 1, destino.Coluna);
            }
            else
            {
                return new Posicao(destino.Linha - 1, destino.Coluna);
            }
        }

        public Peca Promover(Peca peao, Posicao destino)
        {
            _tab.RetirarPeca(destino);
            Peca dama = new Dama(_tab, peao.CorPeca);
            _tab.ColocarPeca(dama, destino);
            return dama;
        }
    }
}
