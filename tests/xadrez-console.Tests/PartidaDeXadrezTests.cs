using tabuleiro;
using xadrez;

namespace xadrez_console.Tests
{
    public class PartidaDeXadrezTests
    {
        private readonly PartidaDeXadrez _partida = new();

        [Fact]
        public void RealizaJogada_CapturaNormalDoPeaoVulneravelRecusadaPorXeque_DevolvePeaoCapturadoParaSuaCasa()
        {
            Jogar("e2", "e4"); Jogar("a7", "a6");
            Jogar("e1", "e2"); Jogar("a6", "a5");
            Jogar("e2", "f3"); Jogar("a5", "a4");
            Jogar("f3", "g4"); Jogar("d7", "d5");

            Assert.Throws<TabuleiroException>(() => Jogar("e4", "d5"));

            Assert.IsType<Peao>(PecaEm("d5"));
            Assert.Null(PecaEm("d4"));
        }

        [Fact]
        public void RealizaJogada_EnPassant_CapturaOPeaoAoLadoDaOrigem()
        {
            Jogar("e2", "e4"); Jogar("a7", "a6");
            Jogar("e4", "e5"); Jogar("d7", "d5");

            Jogar("e5", "d6");

            Assert.IsType<Peao>(PecaEm("d6"));
            Assert.Null(PecaEm("d5"));
            Assert.Null(PecaEm("e5"));
        }

        [Fact]
        public void RealizaJogada_RoquePequeno_TorrePulaParaOLadoDoRei()
        {
            Jogar("e2", "e4"); Jogar("a7", "a6");
            Jogar("g1", "f3"); Jogar("a6", "a5");
            Jogar("f1", "e2"); Jogar("a5", "a4");

            Jogar("e1", "g1");

            Assert.IsType<Rei>(PecaEm("g1"));
            Assert.IsType<Torre>(PecaEm("f1"));
            Assert.Null(PecaEm("h1"));
        }

        [Fact]
        public void RealizaJogada_RoqueGrande_TorrePulaParaOLadoDoRei()
        {
            Jogar("d2", "d4"); Jogar("a7", "a6");
            Jogar("b1", "c3"); Jogar("a6", "a5");
            Jogar("c1", "f4"); Jogar("a5", "a4");
            Jogar("d1", "d2"); Jogar("h7", "h6");

            Jogar("e1", "c1");

            Assert.IsType<Rei>(PecaEm("c1"));
            Assert.IsType<Torre>(PecaEm("d1"));
            Assert.Null(PecaEm("a1"));
        }

        [Fact]
        public void RealizaJogada_RoqueRecusadoPorXeque_DevolveReiETorreSemContarMovimento()
        {
            Jogar("e2", "e4"); Jogar("e7", "e5");
            Jogar("g1", "h3"); Jogar("f8", "c5");
            Jogar("f1", "e2"); Jogar("d7", "d6");
            Jogar("f2", "f4"); Jogar("a7", "a6");

            Assert.Throws<TabuleiroException>(() => Jogar("e1", "g1"));

            Peca rei = PecaEm("e1");
            Peca torre = PecaEm("h1");
            Assert.IsType<Rei>(rei);
            Assert.IsType<Torre>(torre);
            Assert.Null(PecaEm("f1"));
            Assert.Null(PecaEm("g1"));
            Assert.Equal(0, rei.QteMovimentos);
            Assert.Equal(0, torre.QteMovimentos);
        }

        [Fact]
        public void ValidarPosicaoDeDestino_RoquePequenoComReiPassandoPorCasaAtacada_LancaExcecao()
        {
            Jogar("e2", "e4"); Jogar("b7", "b6");
            Jogar("g1", "f3"); Jogar("c8", "a6");
            Jogar("g2", "g3"); Jogar("a7", "a5");
            Jogar("f1", "h3"); Jogar("a5", "a4");

            Assert.Throws<TabuleiroException>(() => _partida.ValidarPosicaoDeDestino(Posicao("e1"), Posicao("g1")));
        }

        [Fact]
        public void ValidarPosicaoDeDestino_RoqueGrandeComReiPassandoPorCasaAtacada_LancaExcecao()
        {
            Jogar("e2", "e4"); Jogar("d7", "d6");
            Jogar("b1", "c3"); Jogar("c8", "g4");
            Jogar("d2", "d3"); Jogar("a7", "a6");
            Jogar("c1", "e3"); Jogar("a6", "a5");
            Jogar("d1", "d2"); Jogar("a5", "a4");

            Assert.Throws<TabuleiroException>(() => _partida.ValidarPosicaoDeDestino(Posicao("e1"), Posicao("c1")));
        }

        [Fact]
        public void ValidarPosicaoDeDestino_RoqueGrandeComPecaEntreReiETorre_LancaExcecao()
        {
            Jogar("d2", "d4"); Jogar("a7", "a6");
            Jogar("c1", "f4"); Jogar("a6", "a5");
            Jogar("d1", "d2"); Jogar("a5", "a4");

            Assert.Throws<TabuleiroException>(() => _partida.ValidarPosicaoDeDestino(Posicao("e1"), Posicao("c1")));
        }

        [Fact]
        public void ValidarPosicaoDeDestino_RoqueComReiQueJaSeMoveu_LancaExcecao()
        {
            Jogar("e2", "e4"); Jogar("a7", "a6");
            Jogar("g1", "f3"); Jogar("a6", "a5");
            Jogar("f1", "e2"); Jogar("a5", "a4");
            Jogar("e1", "f1"); Jogar("h7", "h6");
            Jogar("f1", "e1"); Jogar("h6", "h5");

            Assert.Throws<TabuleiroException>(() => _partida.ValidarPosicaoDeDestino(Posicao("e1"), Posicao("g1")));
        }

        [Fact]
        public void ValidarPosicaoDeDestino_RoqueComTorreQueJaSeMoveu_LancaExcecao()
        {
            Jogar("e2", "e4"); Jogar("a7", "a6");
            Jogar("g1", "f3"); Jogar("a6", "a5");
            Jogar("f1", "e2"); Jogar("a5", "a4");
            Jogar("h1", "g1"); Jogar("h7", "h6");
            Jogar("g1", "h1"); Jogar("h6", "h5");

            Assert.Throws<TabuleiroException>(() => _partida.ValidarPosicaoDeDestino(Posicao("e1"), Posicao("g1")));
        }

        [Fact]
        public void ValidarPosicaoDeDestino_RoqueComReiEmXeque_LancaExcecao()
        {
            Jogar("e2", "e4"); Jogar("e7", "e5");
            Jogar("g1", "f3"); Jogar("a7", "a6");
            Jogar("f1", "c4"); Jogar("a6", "a5");
            Jogar("d2", "d3"); Jogar("f8", "b4");

            Assert.True(_partida.Xeque);
            Assert.Throws<TabuleiroException>(() => _partida.ValidarPosicaoDeDestino(Posicao("e1"), Posicao("g1")));
        }

        [Fact]
        public void RealizaJogada_MateDoLouco_TerminaAPartidaComPretasVencendo()
        {
            Jogar("f2", "f3"); Jogar("e7", "e5");
            Jogar("g2", "g4");

            Jogar("d8", "h4");

            Assert.True(_partida.Xeque);
            Assert.True(_partida.Terminada);
            Assert.Equal(Cor.Preta, _partida.JogadorAtual);
        }

        [Fact]
        public void RealizaJogada_MatePastor_TerminaAPartidaComBrancasVencendo()
        {
            Jogar("e2", "e4"); Jogar("e7", "e5");
            Jogar("f1", "c4"); Jogar("b8", "c6");
            Jogar("d1", "h5"); Jogar("g8", "f6");

            Jogar("h5", "f7");

            Assert.True(_partida.Xeque);
            Assert.True(_partida.Terminada);
            Assert.Equal(Cor.Branca, _partida.JogadorAtual);
        }

        [Fact]
        public void RealizaJogada_XequeComDefesa_NaoTerminaAPartidaENaoAlteraOTabuleiro()
        {
            Jogar("e2", "e4"); Jogar("f7", "f6");

            Jogar("d1", "h5");

            Assert.True(_partida.Xeque);
            Assert.False(_partida.Terminada);
            Assert.Equal(Cor.Preta, _partida.JogadorAtual);
            Assert.Equal(16, _partida.PecasEmJogo(Cor.Preta).Count);
            Assert.IsType<Rei>(PecaEm("e8"));
            Assert.IsType<Peao>(PecaEm("g7"));
        }

        private void Jogar(string origem, string destino)
        {
            _partida.RealizaJogada(Posicao(origem), Posicao(destino));
        }

        private Peca PecaEm(string casa)
        {
            return _partida.Tab.Peca(Posicao(casa));
        }

        private static Posicao Posicao(string casa)
        {
            return new PosicaoXadrez(casa[0], casa[1] - '0').ToPosicao();
        }
    }
}
