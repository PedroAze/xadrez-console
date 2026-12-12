using tabuleiro;
using xadrez;

namespace xadrez_console.Tests
{
    public class MovimentosPossiveisTests
    {
        private readonly PartidaDeXadrez _partida = new();

        [Fact]
        public void Torre_DeslizaNasQuatroDirecoesAteBloquearOuCapturar()
        {
            Jogar("a2", "a4"); Jogar("h7", "h6");
            Jogar("a1", "a3"); Jogar("h6", "h5");
            Jogar("a3", "d3"); Jogar("h5", "h4");

            string[] movimentos = MovimentosDe("d3");

            Assert.Equal(new[] { "a3", "b3", "c3", "d4", "d5", "d6", "d7", "e3", "f3", "g3", "h3" }, movimentos);
        }

        [Fact]
        public void Bispo_DeslizaNaDiagonalECapturaAPrimeiraPecaInimiga()
        {
            Jogar("e2", "e4"); Jogar("a7", "a6");
            Jogar("f1", "c4"); Jogar("b7", "b6");

            string[] movimentos = MovimentosDe("c4");

            Assert.Equal(new[] { "a6", "b3", "b5", "d3", "d5", "e2", "e6", "f1", "f7" }, movimentos);
        }

        [Fact]
        public void Dama_DeslizaEmLinhaRetaENaDiagonal()
        {
            Jogar("e2", "e4"); Jogar("a7", "a6");
            Jogar("d2", "d4"); Jogar("a6", "a5");

            string[] movimentos = MovimentosDe("d1");

            Assert.Equal(new[] { "d2", "d3", "e2", "f3", "g4", "h5" }, movimentos);
        }

        [Fact]
        public void Cavalo_NoCentro_SaltaParaAsOitoCasasEmL()
        {
            Jogar("b1", "c3"); Jogar("a7", "a6");
            Jogar("c3", "d5"); Jogar("a6", "a5");

            string[] movimentos = MovimentosDe("d5");

            Assert.Equal(new[] { "b4", "b6", "c3", "c7", "e3", "e7", "f4", "f6" }, movimentos);
        }

        [Fact]
        public void Cavalo_NaoSaltaParaCasaDaPropriaPeca()
        {
            string[] movimentos = MovimentosDe("b1");

            Assert.Equal(new[] { "a3", "c3" }, movimentos);
        }

        [Fact]
        public void Rei_AndaUmaCasaEmQualquerDirecaoMenosOndeTemPecaPropria()
        {
            Jogar("e2", "e4"); Jogar("a7", "a6");
            Jogar("e1", "e2"); Jogar("a6", "a5");
            Jogar("e2", "e3"); Jogar("a5", "a4");

            string[] movimentos = MovimentosDe("e3");

            Assert.Equal(new[] { "d3", "d4", "e2", "f3", "f4" }, movimentos);
        }

        [Fact]
        public void Peao_NoPrimeiroMovimento_AvancaUmaOuDuasCasas()
        {
            Assert.Equal(new[] { "e3", "e4" }, MovimentosDe("e2"));
            Assert.Equal(new[] { "d5", "d6" }, MovimentosDe("d7"));
        }

        [Fact]
        public void Peao_QueJaSeMoveu_AvancaSoUmaCasa()
        {
            Jogar("e2", "e3"); Jogar("d7", "d6");

            Assert.Equal(new[] { "e4" }, MovimentosDe("e3"));
            Assert.Equal(new[] { "d5" }, MovimentosDe("d6"));
        }

        [Fact]
        public void Peao_BloqueadoNaFrente_NaoAvanca()
        {
            Jogar("e2", "e4"); Jogar("e7", "e5");

            Assert.Empty(MovimentosDe("e4"));
            Assert.Empty(MovimentosDe("e5"));
        }

        [Fact]
        public void Peao_ComCasaDoPuloDuploOcupada_AvancaSoUmaCasa()
        {
            Jogar("b1", "c3"); Jogar("a7", "a6");
            Jogar("c3", "e4"); Jogar("a6", "a5");

            Assert.Equal(new[] { "e3" }, MovimentosDe("e2"));
        }

        [Fact]
        public void PeaoPreto_ComPecaNaCasaDaFrente_NaoPulaPorCimaNoAvancoDuplo()
        {
            Jogar("g1", "f3"); Jogar("a7", "a6");
            Jogar("f3", "d4"); Jogar("a6", "a5");
            Jogar("d4", "e6"); Jogar("a5", "a4");

            Assert.Empty(MovimentosDe("e7"));
        }

        [Fact]
        public void PeaoBranco_ComPecaNaCasaDaFrente_NaoPulaPorCimaNoAvancoDuplo()
        {
            Jogar("a2", "a3"); Jogar("g8", "f6");
            Jogar("a3", "a4"); Jogar("f6", "d5");
            Jogar("h2", "h3"); Jogar("d5", "e3");

            Assert.Empty(MovimentosDe("e2"));
        }

        [Fact]
        public void Peao_AoLadoDePeaoQueNaoEstaVulneravel_NaoCapturaEnPassant()
        {
            Jogar("e2", "e4"); Jogar("d7", "d6");
            Jogar("e4", "e5"); Jogar("d6", "d5");

            Assert.Equal(new[] { "e6" }, MovimentosDe("e5"));
        }

        [Fact]
        public void Peao_CapturaNaDiagonalParaFrente()
        {
            Jogar("e2", "e4"); Jogar("d7", "d5");

            Assert.Equal(new[] { "d5", "e5" }, MovimentosDe("e4"));
            Assert.Equal(new[] { "d4", "e4" }, MovimentosDe("d5"));
        }

        [Fact]
        public void PeaoBranco_AoLadoDoVulneravel_PodeCapturarEnPassant()
        {
            Jogar("e2", "e4"); Jogar("a7", "a6");
            Jogar("e4", "e5"); Jogar("d7", "d5");

            Assert.Equal(new[] { "d6", "e6" }, MovimentosDe("e5"));
        }

        [Fact]
        public void PeaoPreto_AoLadoDoVulneravel_PodeCapturarEnPassant()
        {
            Jogar("a2", "a3"); Jogar("d7", "d5");
            Jogar("a3", "a4"); Jogar("d5", "d4");
            Jogar("e2", "e4");

            Assert.Equal(new[] { "d3", "e3" }, MovimentosDe("d4"));
        }

        private string[] MovimentosDe(string casa)
        {
            bool[,] mat = _partida.Tab.PecaExistente(Posicao(casa)).MovimentosPossiveis();
            var casas = new List<string>();
            for (int linha = 0; linha < 8; linha++)
            {
                for (int coluna = 0; coluna < 8; coluna++)
                {
                    if (mat[linha, coluna])
                    {
                        casas.Add($"{(char)('a' + coluna)}{8 - linha}");
                    }
                }
            }
            casas.Sort();
            return casas.ToArray();
        }

        private void Jogar(string origem, string destino)
        {
            _partida.RealizaJogada(Posicao(origem), Posicao(destino));
        }

        private static Posicao Posicao(string casa)
        {
            return new PosicaoXadrez(casa[0], casa[1] - '0').ToPosicao();
        }
    }
}
