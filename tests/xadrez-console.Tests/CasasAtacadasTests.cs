using tabuleiro;
using xadrez;

namespace xadrez_console.Tests
{
    public class CasasAtacadasTests
    {
        private readonly PartidaDeXadrez _partida = new();

        [Fact]
        public void CasasAtacadas_Peao_AtacaAsDiagonaisMesmoVazias()
        {
            bool[,] atacadas = PecaEm("e2").CasasAtacadas();

            Assert.True(Em(atacadas, "d3"));
            Assert.True(Em(atacadas, "f3"));
        }

        [Fact]
        public void CasasAtacadas_Peao_NaoAtacaACasaDaFrente()
        {
            bool[,] atacadas = PecaEm("e2").CasasAtacadas();

            Assert.False(Em(atacadas, "e3"));
            Assert.False(Em(atacadas, "e4"));
        }

        [Fact]
        public void CasasAtacadas_ReiComRoqueDisponivel_NaoIncluiACasaDoRoque()
        {
            Jogar("e2", "e4"); Jogar("a7", "a6");
            Jogar("g1", "f3"); Jogar("a6", "a5");
            Jogar("f1", "e2"); Jogar("a5", "a4");
            Peca rei = PecaEm("e1");

            bool[,] atacadas = rei.CasasAtacadas();

            Assert.True(rei.MovimentoPossivel(Posicao("g1")));
            Assert.True(Em(atacadas, "f1"));
            Assert.False(Em(atacadas, "g1"));
        }

        private void Jogar(string origem, string destino)
        {
            _partida.RealizaJogada(Posicao(origem), Posicao(destino));
        }

        private Peca PecaEm(string casa)
        {
            return _partida.Tab.PecaExistente(Posicao(casa));
        }

        private static bool Em(bool[,] mat, string casa)
        {
            Posicao pos = Posicao(casa);
            return mat[pos.Linha, pos.Coluna];
        }

        private static Posicao Posicao(string casa)
        {
            return new PosicaoXadrez(casa[0], casa[1] - '0').ToPosicao();
        }
    }
}
