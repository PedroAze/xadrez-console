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
