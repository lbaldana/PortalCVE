namespace DataEntry.HUB.Application;

// Perfil HUB = Central de Cadastro ou Administrador, conferido no cadastro do usuário (não só no cabeçalho da requisição)
public interface IPerfilUsuario
{
    Task<bool> EhHubAsync(CancellationToken cancellationToken);
}
