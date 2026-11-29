namespace RetroGames.WebApi.ApiModels;

// Saída: os dados da plataforma que vão no JSON.
public class ListarPlataformaResponseApiModel
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Fabricante { get; set; } = string.Empty;
    public int AnoLancamento { get; set; }
}

// Entrada da inclusão. O cliente só envia o que pode alterar: nunca o id.
public class InserirPlataformaRequestApiModel
{
    public string Nome { get; set; } = string.Empty;
    public string Fabricante { get; set; } = string.Empty;
    public int AnoLancamento { get; set; }
}

// Entrada da alteração. O id vem da rota, e não do corpo.
public class AlterarPlataformaRequestApiModel
{
    public string Nome { get; set; } = string.Empty;
    public string Fabricante { get; set; } = string.Empty;
    public int AnoLancamento { get; set; }
}

public class ListarGeneroResponseApiModel
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
}

public class ListarCondicaoJogoResponseApiModel
{
    public int Id { get; set; }
    public string Descricao { get; set; } = string.Empty;
}
