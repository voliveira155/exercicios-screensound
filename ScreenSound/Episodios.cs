class Episodios
{
    public Episodios(int numEpisodio, string titulo, int duracao)
    {
        NumEpisodio = numEpisodio;
        Titulo = titulo;
        Duracao = duracao;
    }

    List<string> convidados = new();
    public int NumEpisodio { get; }
    public string Titulo { get; }
    public int Duracao { get; }
    public string DescricaoResumida
        => $"Resumo do EP {NumEpisodio} - {Titulo} - ({Duracao}min) - " +
        $"{string.Join(", ", convidados)}";

    public void AdicionarConvidados(string convidado)
    {
        convidados.Add(convidado);
    }
}