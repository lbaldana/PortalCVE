namespace DataEntry.Opportunity.Domain.Interfaces.Repositories.HUB;

// Quem vê todas as solicitações não excluídas: Central de Cadastro e Administrador, pelo perfil escolhido no login e confirmado no cadastro.
// Os demais seguem a regra da solicitação (criador, mesmo projeto, Responsável Hub e Team Member).
// Vale para o usuário da requisição: só combina com consultas feitas com o e-mail desse mesmo usuário.
public interface IHUBVisaoTotal
{
    Task<bool> VeTodasAsync(CancellationToken cancellationToken);
}
