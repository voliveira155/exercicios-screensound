class Podcast
{
    private List<Episodios> episodios = new();
    public Podcast(string nome, string host)
    {
        Nome = nome;
        Host = host;
    }
    public string Nome { get; }
    public string Host { get; }
    public int TotalEpisodios => episodios.Count;

    public void AdicionarEpisodio(Episodios epi)
    {
        episodios.Add(epi);
    }

    public void ExibirDetalhes()
    {
        Console.WriteLine($"Podcast {Nome} apresentado por {Host}\n");
        foreach (var item in episodios.OrderBy(e => e.NumEpisodio))
        {
            Console.WriteLine($"{item.DescricaoResumida}.");
        }
        Console.WriteLine($"\nO podcast possui {TotalEpisodios} episodios.");
    }
}

