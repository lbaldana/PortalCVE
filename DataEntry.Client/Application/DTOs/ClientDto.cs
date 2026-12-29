namespace DataEntry.Client.Application.DTOs;

public class ClientResponseDto
{
    #region proporiedade

    public bool encontrado { get; set; } = false;

    public List<ClientDto?> clientes { get; set; }

    public string message { get; set; } = "Tipo de documento sem consulta";

    #endregion
}

public class ClientDto
{
    #region properties
    
    public string? Nome { get; set; } = string.Empty;
    
    public string? Documento { get; set; } = string.Empty;
        
    public string? Gup { get; set; } = string.Empty;
    
    public int? Status { get; set; }

    #endregion
}

public static class ClientResponseFactory
{
    public static ClientResponseDto? GetRetorno(List<ClientDto?> clients)
    {
        var mensagem = (clients.Count()) > 1 ? $@"Lista de { clients.Count() } clientes retornada" : "Cliente encontrado com sucesso";

        var response = new ClientResponseDto()
        {
            encontrado = true,
            clientes = clients,
            message = mensagem
        };

        return (clients is not null) ? response : new ClientResponseDto();
    }
}
