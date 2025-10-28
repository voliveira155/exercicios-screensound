
// nome
// artista
// duracao
// disponivel

//Musica musica1 = new Musica();
//musica1.Nome = "Gunslinger";
//musica1.Artista = "Avenged Sevenfold";
//musica1.Duracao = 456;
//musica1.Disponivel = false;

//Musica musica2 = new Musica();
//musica2.Nome = "Homesick";
//musica2.Artista = "ADTR";
//musica2.Duracao = 223;
//musica2.Disponivel = true;

////musica1.ExibirFichaTecnica();
////musica2.ExibirFichaTecnica();

//Console.WriteLine(musica1.DescricaoResumida);

//musica1.ExibirArtistaMusica();

////////////////////////////////////////

//Banda queen = new Banda("Queen");
//Album albumQueen = new Album("A night at the opera");
//Musica musica1 = new Musica(queen, "Love of my life")
//{
//    Duracao = 213,
//    Disponivel = true,
//};

//Musica musica2 = new Musica(queen, "Bohemian Rhapsody");
//musica2.Duracao = 354;
//musica2.Disponivel = false;

//queen.AdicionarAlbum(albumQueen);
//albumQueen.AdicionarMusica(musica1);
//albumQueen.AdicionarMusica(musica2);

//musica1.ExibirFichaTecnica();
//musica2.ExibirFichaTecnica();
//albumQueen.ExibirMusicasDoAlbum();
//queen.ExibirDiscografia();

////////////////////////////////////////



Episodios e2 = new(3, "Episodio Tres", 10);
e2.AdicionarConvidados("Test");
e2.AdicionarConvidados("Juca");
//Console.WriteLine(e2.DescricaoResumida);

Episodios e1 = new(1, "Episodio Um", 100);
e1.AdicionarConvidados("Marcia");
e1.AdicionarConvidados("Marisa");
//Console.WriteLine(e1.DescricaoResumida);

Podcast p1 = new Podcast("Killer Show", "Jimmy");
p1.AdicionarEpisodio(e2);
p1.AdicionarEpisodio(e1);

p1.ExibirDetalhes();