namespace DataEntry.HUB.Application;

// Cadastro de clientes do portal (Client.Client). GUP = Descrição do Controlador, o que a tela do cliente mostra como GUP.
public interface IClienteCadastro
{
    // Pelo id do cadastro; sem id, pelo documento quando há um único cliente. null: não achou ou o cadastro não respondeu.
    Task<ClienteGup?> GupAsync(int? clienteId, string? documento, CancellationToken cancellationToken);
}

public sealed record ClienteGup(int ClienteId, string? Gup, int? Status = null);
