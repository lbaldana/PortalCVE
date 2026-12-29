using DataEntry.Client.Application.DTOs;
using DataEntry.Client.Application.Interfaces;
using DataEntry.Client.Domain.Enums;
using DataEntry.Infrastructure.Persistence.Contexts;
using DataEntry.Opportunity.Domain.Enums;
using DataEntry.Opportunity.Domain.Interfaces.Gateways;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace DataEntry.Infrastructure.Services
{
    /// <summary>
    /// Consulta ao Portal de Clientes (contexto Client) para a etapa Dados Gerais.
    /// Roda em um escopo de DI próprio: se a consulta estourar o tempo, o DbContext da requisição
    /// continua livre para gravar o log e o resultado.
    /// </summary>
    public class ClientPortalGateway : IClientPortalGateway
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<ClientPortalGateway> _logger;

        public ClientPortalGateway(IServiceScopeFactory scopeFactory, ILogger<ClientPortalGateway> logger)
        {
            _scopeFactory = scopeFactory;
            _logger = logger;
        }

        public async Task<ClientPortalLookupResult> FindByDocumentAsync(
            OpportunityDocumentTypeEnum documentType,
            string normalizedDocumentNumber,
            string? clientName,
            CancellationToken cancellationToken)
        {
            var scope = _scopeFactory.CreateAsyncScope();
            Task<IEnumerable<ClientInfoDto>>? search = null;

            try
            {
                var clientService = scope.ServiceProvider.GetRequiredService<IClientService>();

                // O documento é o identificador principal (item 3.4); o nome não filtra a busca.
                search = clientService.SearchClientsAsync(orgRegNumber: null, taxID: normalizedDocumentNumber, companyName: null);
                var found = (await search.WaitAsync(cancellationToken)).ToList();

                var candidates = found
                    .Where(c => c.StatusID != (int)ClientStatusEnum.Descartado)
                    .ToList();

                var registered = candidates
                    .Where(c => c.StatusID != (int)ClientStatusEnum.Draft)
                    .OrderByDescending(c => c.IsActive)
                    .ThenByDescending(c => c.ModifiedDate)
                    .FirstOrDefault();

                if (registered == null)
                {
                    var hasDraft = candidates.Any(c => c.StatusID == (int)ClientStatusEnum.Draft);
                    return new ClientPortalLookupResult
                    {
                        Result = ClientLookupResultEnum.NaoLocalizado,
                        Message = hasDraft
                            ? "Existe apenas um cadastro em rascunho para este documento no Portal de Clientes. Conclua o cadastro e consulte novamente."
                            : "Não foi encontrado cadastro no Portal de Clientes para o documento consultado.",
                        RawPayload = JsonSerializer.Serialize(new { total = found.Count, drafts = hasDraft })
                    };
                }

                var info = new PortalClientInfo
                {
                    ClientId = registered.ClientID,
                    OrgId = registered.OrgID,
                    OrgName = registered.OrgName,
                    EntityName = registered.EntityName,
                    TaxId = registered.TaxID,
                    Address = registered.Address,
                    City = registered.City,
                    State = registered.State,
                    Gup = registered.GupClientGroup,
                    Status = registered.StatusID.HasValue && Enum.IsDefined(typeof(ClientStatusEnum), registered.StatusID.Value)
                        ? StatusLabel((ClientStatusEnum)registered.StatusID.Value)
                        : null
                };

                var nameMatches = string.IsNullOrWhiteSpace(clientName) ||
                                  (registered.OrgName ?? "").Contains(clientName.Trim(), StringComparison.OrdinalIgnoreCase) ||
                                  (registered.EntityName ?? "").Contains(clientName.Trim(), StringComparison.OrdinalIgnoreCase);

                return new ClientPortalLookupResult
                {
                    Result = ClientLookupResultEnum.Localizado,
                    Message = nameMatches
                        ? "Cliente localizado no Portal de Clientes."
                        : "Cliente localizado no Portal de Clientes. O nome cadastrado difere do nome informado: confira os dados antes de confirmar.",
                    Client = info,
                    RawPayload = JsonSerializer.Serialize(new
                    {
                        total = found.Count,
                        info.ClientId,
                        info.OrgId,
                        info.OrgName,
                        info.TaxId,
                        statusId = registered.StatusID,
                        nameMatches
                    })
                };
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                _logger.LogWarning("Portal de Clientes: tempo excedido na consulta do documento {Document}", Mask(normalizedDocumentNumber));
                return new ClientPortalLookupResult
                {
                    Result = ClientLookupResultEnum.TempoExcedido,
                    Message = "O Portal de Clientes não respondeu a tempo. Não foi possível validar o cadastro. Tente novamente."
                };
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "Portal de Clientes indisponível (SQL {Number})", ex.Number);
                return new ClientPortalLookupResult
                {
                    Result = ClientLookupResultEnum.PortalIndisponivel,
                    Message = "O Portal de Clientes está indisponível. Não foi possível validar o cadastro. Tente novamente.",
                    RawPayload = JsonSerializer.Serialize(new { sqlError = ex.Number })
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro técnico na integração com o Portal de Clientes");
                return new ClientPortalLookupResult
                {
                    Result = ClientLookupResultEnum.ErroIntegracao,
                    Message = "Erro técnico na integração com o Portal de Clientes. Não foi possível validar o cadastro. Tente novamente.",
                    RawPayload = JsonSerializer.Serialize(new { error = ex.GetType().Name })
                };
            }
            finally
            {
                // Se a consulta ainda estiver em execução (timeout), descarta o escopo só ao final dela.
                if (search != null && !search.IsCompleted)
                    _ = search.ContinueWith(_ => scope.DisposeAsync().AsTask(), TaskScheduler.Default).Unwrap();
                else
                    await scope.DisposeAsync();
            }
        }

        private static string StatusLabel(ClientStatusEnum status) => status switch
        {
            ClientStatusEnum.Draft => "Rascunho",
            ClientStatusEnum.PendingCentralCadastro => "Pendente Central de Cadastro",
            ClientStatusEnum.EmAnalise => "Em análise",
            ClientStatusEnum.ValidadoCentralCadastro => "Validado",
            ClientStatusEnum.Cadastrado => "Cadastrado",
            ClientStatusEnum.AnaliseDeRisco => "Análise de risco",
            ClientStatusEnum.Finalizado => "Finalizado",
            ClientStatusEnum.Descartado => "Descartado",
            _ => status.ToString()
        };

        private static string Mask(string document) =>
            document.Length <= 4 ? "****" : new string('*', document.Length - 4) + document[^4..];
    }

    /// <summary>Diretório corporativo (Identity.User) para os campos de pesquisa de pessoa.</summary>
    public class PeopleDirectoryGateway : IPeopleDirectoryGateway
    {
        private readonly DataEntryDbContext _context;

        public PeopleDirectoryGateway(DataEntryDbContext context)
        {
            _context = context;
        }

        public async Task<IReadOnlyList<PersonInfo>> SearchActiveAsync(string term, int take)
        {
            var pattern = $"%{term.Replace("[", "[[]").Replace("%", "[%]").Replace("_", "[_]")}%";

            return await _context.Users
                .AsNoTracking()
                .Where(u => u.IsActive && (EF.Functions.Like(u.Name, pattern) || EF.Functions.Like(u.Email, pattern)))
                .OrderBy(u => u.Name)
                .Take(take)
                .Select(u => new PersonInfo(u.UserID, u.Name, u.Email, u.IsActive))
                .ToListAsync();
        }

        public async Task<IReadOnlyList<PersonInfo>> GetByIdsAsync(IEnumerable<int> userIds)
        {
            var ids = userIds.Distinct().ToList();
            if (ids.Count == 0) return Array.Empty<PersonInfo>();

            return await _context.Users
                .AsNoTracking()
                .Where(u => ids.Contains(u.UserID))
                .Select(u => new PersonInfo(u.UserID, u.Name, u.Email, u.IsActive))
                .ToListAsync();
        }
    }
}
