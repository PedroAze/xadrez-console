using tabuleiro;
using xadrez;

namespace xadrez_console.Tests
{
    public class JogadasEspeciaisTests
    {
        private readonly PartidaDeXadrez _partida = new();

        [Fact]
        public void EhRoque_ReiAndaDuasColunasParaDireita_RetornaVerdadeiro()
        {
            Peca rei = PecaEm('e', 1);

            bool resultado = JogadasEspeciais.EhRoque(rei, Posicao('e', 1), Posicao('g', 1));

            Assert.True(resultado);
        }

        [Fact]
        public void EhRoque_ReiAndaDuasColunasParaEsquerda_RetornaVerdadeiro()
        {
            Peca rei = PecaEm('e', 1);

            bool resultado = JogadasEspeciais.EhRoque(rei, Posicao('e', 1), Posicao('c', 1));

            Assert.True(resultado);
        }

        [Fact]
        public void EhRoque_ReiAndaUmaColuna_RetornaFalso()
        {
            Peca rei = PecaEm('e', 1);

            bool resultado = JogadasEspeciais.EhRoque(rei, Posicao('e', 1), Posicao('f', 1));

            Assert.False(resultado);
        }

        [Fact]
        public void EhRoque_TorreAndaDuasColunas_RetornaFalso()
        {
            Peca torre = PecaEm('a', 1);

            bool resultado = JogadasEspeciais.EhRoque(torre, Posicao('a', 1), Posicao('c', 1));

            Assert.False(resultado);
        }

        [Fact]
        public void EhEnPassant_PeaoVaiParaCasaAlvo_RetornaVerdadeiro()
        {
            Peca peaoBranco = PecaEm('e', 2);
            Peca peaoPreto = PecaEm('d', 7);

            bool resultado = JogadasEspeciais.EhEnPassant(peaoBranco, Posicao('d', 6), peaoPreto, Posicao('d', 6));

            Assert.True(resultado);
        }

        [Fact]
        public void EhEnPassant_PeaoCapturaOVulneravelNaCasaDele_RetornaFalso()
        {
            Peca peaoBranco = PecaEm('e', 2);
            Peca peaoPreto = PecaEm('d', 7);

            bool resultado = JogadasEspeciais.EhEnPassant(peaoBranco, Posicao('d', 5), peaoPreto, Posicao('d', 6));

            Assert.False(resultado);
        }

        [Fact]
        public void EhEnPassant_PeaoDaMesmaCorDoVulneravelVaiParaCasaAlvo_RetornaFalso()
        {
            Peca outroPeaoPreto = PecaEm('c', 7);
            Peca peaoPreto = PecaEm('d', 7);

            bool resultado = JogadasEspeciais.EhEnPassant(outroPeaoPreto, Posicao('d', 6), peaoPreto, Posicao('d', 6));

            Assert.False(resultado);
        }

        [Fact]
        public void EhEnPassant_PecaQueNaoEPeaoVaiParaCasaAlvo_RetornaFalso()
        {
            Peca cavaloBranco = PecaEm('b', 1);
            Peca peaoPreto = PecaEm('d', 7);

            bool resultado = JogadasEspeciais.EhEnPassant(cavaloBranco, Posicao('d', 6), peaoPreto, Posicao('d', 6));

            Assert.False(resultado);
        }

        [Fact]
        public void EhEnPassant_SemCasaAlvo_RetornaFalso()
        {
            Peca peaoBranco = PecaEm('e', 2);

            bool resultado = JogadasEspeciais.EhEnPassant(peaoBranco, Posicao('d', 3), null, null);

            Assert.False(resultado);
        }

        private Peca PecaEm(char coluna, int linha)
        {
            return _partida.Tab.PecaExistente(Posicao(coluna, linha));
        }

        private static Posicao Posicao(char coluna, int linha)
        {
            return new PosicaoXadrez(coluna, linha).ToPosicao();
        }
    }
}
