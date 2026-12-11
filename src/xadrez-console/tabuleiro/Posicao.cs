namespace tabuleiro
{
    record Posicao(int Linha, int Coluna)
    {
        public override string ToString()
        {
            return Linha
                + ", "
                + Coluna;
        }
    }
}
