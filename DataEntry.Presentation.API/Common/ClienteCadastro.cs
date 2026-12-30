using DataEntry.HUB.Application;
using DataEntry.Infrastructure.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;

namespace DataEntry.Presentation.Common;

// GUP do cadastro de clientes: coluna ControllerDescription (Views/Client/Create.cshtml, "Cliente possui controlador/GUP").
// Cliente que é a própria controladora (IsGlobalController) sem descrição: o GUP é o nome do próprio cliente.
// Mesma regra na consulta do formulário no portal (FormularioSolicitacaoClienteController.GupDoCadastro).
public sealed class ClienteCadastro(DataEntryDbContext context, ILogger<ClienteCadastro> logger) : IClienteCadastro
{
    private const int Descartado = (int)DataEntry.Client.Domain.Enums.ClientStatusEnum.Descartado;

    public async Task<ClienteGup?> GupAsync(int? clienteId, string? documento, CancellationToken cancellationToken)
    {
        try
        {
            var digitos = new string((documento ?? string.Empty).Where(char.IsDigit).ToArray());
            var texto = documento?.Trim();
            // Sem documento na solicitação não há com o que conferir: fica o GUP gravado
            if (string.IsNullOrEmpty(texto))
                return null;
            // Cliente descartado não vale, como na consulta do formulário (FormularioSolicitacaoClienteController)
            var ativos = context.Clients.AsNoTracking().Where(c => c.StatusID == null || c.StatusID < Descartado);
            if (clienteId is > 0)
            {
                // O id vale só para o cadastro do mesmo documento da solicitação (id antigo ou de outro cliente é ignorado)
                var porId = await ativos.Where(c => c.ClientID == clienteId.Value)
                    .Select(c => new { c.ClientID, c.ControllerDescription, c.TaxID, c.IsGlobalController, c.EntityName, c.StatusID }).FirstOrDefaultAsync(cancellationToken);
                var taxDigitos = new string((porId?.TaxID ?? string.Empty).Where(char.IsDigit).ToArray());
                if (porId is not null && (digitos.Length > 0 ? taxDigitos == digitos : string.Equals(porId.TaxID?.Trim(), texto, StringComparison.OrdinalIgnoreCase)))
                    return new ClienteGup(porId.ClientID, Gup(porId.ControllerDescription, porId.IsGlobalController, porId.EntityName), porId.StatusID);
            }
            // NIF só de letras: compara o texto; dígitos vazios não casam com cliente sem documento
            var achados = await (digitos.Length > 0 ? ativos.Where(c => c.TaxID == digitos || c.TaxID == texto) : ativos.Where(c => c.TaxID == texto))
                .Select(c => new { c.ClientID, c.ControllerDescription, c.IsGlobalController, c.EntityName, c.StatusID }).Take(2).ToListAsync(cancellationToken);
            return achados.Count == 1 ? new ClienteGup(achados[0].ClientID, Gup(achados[0].ControllerDescription, achados[0].IsGlobalController, achados[0].EntityName), achados[0].StatusID) : null;
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            // Cadastro fora do ar não barra o salvar: o GUP gravado fica como está
            logger.LogWarning(ex, "Cadastro de clientes indisponível para o GUP do formulário");
            return null;
        }
    }

    private static string? Gup(string? descricaoControlador, bool? propriaControladora, string? nome)
        => string.IsNullOrWhiteSpace(descricaoControlador) && propriaControladora == true && !string.IsNullOrWhiteSpace(nome) ? nome.Trim() : descricaoControlador;
}
