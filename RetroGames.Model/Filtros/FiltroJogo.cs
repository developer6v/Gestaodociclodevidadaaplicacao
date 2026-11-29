namespace RetroGames.Model.Filtros;

// Filtro da listagem de jogos. O Service resolve IdGenero em Ids (com LINQ) antes de chamar o Repository.
public class FiltroJogo
{
    // Parte do nome do jogo
    public string? Busca { get; set; }

    public int? IdPlataforma { get; set; }

    // Usado só pelo Service: o Repository não lê tb_jogo_genero
    public int? IdGenero { get; set; }

    // Quando preenchido, restringe a listagem a estes jogos (nulo = sem restrição)
    public List<int>? Ids { get; set; }

    public bool IncluirInativos { get; set; }

    public int Pagina { get; set; } = 1;

    public int TamanhoPagina { get; set; } = 12;
}
