using DataEntry.Client.Application.DTOs;
using DataEntry.Client.Application.DTOs.DataEntry.Client.Application.DTOs;
using DataEntry.Client.Domain.Entities;
using DataEntry.Shared.Common.Interfaces;

namespace DataEntry.Client.Domain.Interfaces.Services
{
    /// <summary>
    /// Domain Service para operações de BCK (Business Continuity & Key Personnel)
    /// </summary>
    public interface IBCKDomainService : IGenericDomainService<BCK>
    {
        /// <summary>
        /// Adiciona uma pessoa ao BCK do cliente
        /// </summary>
        /// <param name="bckPerson">Dados da pessoa BCK</param>
        /// <returns>Pessoa BCK criada</returns>
        Task<BCKPerson> AddBCKPersonAsync(BCKPerson bckPerson);

        /// <summary>
        /// Busca pessoas BCK de um cliente
        /// </summary>
        /// <param name="clientId">ID do cliente</param>
        /// <returns>Lista de pessoas BCK</returns>
        Task<IEnumerable<BCKPerson>> GetBCKPeopleByClientAsync(int clientId);

        Task<IEnumerable<BCKPerson>> GetByClientWithRelationsAsync(int clientId);

        /// <summary>
        /// Busca uma pessoa BCK específica por ID
        /// </summary>
        /// <param name="bckPersonId">ID da pessoa BCK</param>
        /// <returns>Pessoa BCK encontrada ou null</returns>
        Task<BCKPerson?> GetBCKPersonByIdAsync(int bckPersonId);

        /// <summary>
        /// Atualiza uma pessoa BCK
        /// </summary>
        /// <param name="bckPerson">Dados da pessoa BCK</param>
        /// <returns>Pessoa BCK atualizada</returns>
        Task<BCKPerson> UpdateBCKPersonAsync(BCKPerson bckPerson);

        /// <summary>   
        /// Remove uma pessoa BCK
        /// </summary>
        /// <param name="bckPersonId">ID da pessoa BCK</param>
        /// <returns>ID da pessoa BCK removida</returns>
        Task<int> DeactivateBCKPersonAsync(int bckPersonId);

        /// <summary>   
        /// Remove uma pessoa BCK permanentemente
        /// </summary>
        /// <param name="bckPersonId">ID da pessoa BCK</param>
        /// <returns>ID da pessoa BCK removida</returns>
        Task<int> DeleteBCKPersonAsync(int bckPersonId);

        /// <summary>
        /// Salva um executivo completo (Person + BCKPerson + PersonContacts)
        /// </summary>
        /// <param name="executiveDto">Dados do executivo para salvar</param>
        /// <returns>Executivo salvo com dados completos</returns>
        Task<BCKPerson> SaveExecutiveWithPersonAsync(CreateBCKPersonDto executiveDto);

        /// <summary>
        /// Atualiza um executivo completo (Person + BCKPerson + PersonContacts)
        /// </summary>
        /// <param name="executiveDto">Dados do executivo para atualizar</param>
        /// <returns>Executivo atualizado com dados completos</returns>
        Task<BCKPerson> UpdateExecutiveWithPersonAsync(BCKPersonDto executiveDto);

        /// <summary>
        /// Salva ou atualiza dados de BCK (Business e BCKType)
        /// </summary>
        /// <param name="clientId">ID do cliente</param>
        /// <param name="business">Descrição do negócio</param>
        /// <param name="bckTypeId">ID do tipo de BCK</param>
        /// <param name="BCKID_SN">Numero do BCK no ServiceNow</param>
        /// <param name="BCKCreation_SN">Data de Criação BCK no ServiceNow</param>
        /// <param name="BCKFinalization_SN">Data de Finalização do BCK no ServiceNow</param>
        /// <returns>Entidade BCK salva</returns>
        Task<BCK> SaveBCKDataAsync(int clientId, string business, DateTime? LastUpdate, int? bckTypeId, string? BCKID_SN, DateTime? BCKCreation_SN, DateTime? BCKFinalization_SN);

        /// <summary>
        /// Obtém dados de Background Check para um cliente específico
        /// </summary>
        /// <param name="clientId">ID do cliente</param>
        /// <returns>Dados de Background Check</returns>
        Task<BackgroundCheckStepDataDto?> GetBackgroundCheckDataAsync(int clientId);

        /// <summary>
        /// Obtém dados de executivos para um cliente específico
        /// </summary>
        /// <param name="clientId">ID do cliente</param>
        /// <returns>Lista de executivos do cliente</returns>
        Task<List<ExecutivesStepDataDto>?> GetClientExecutivesDataAsync(int clientId);

        /// <summary>
        /// Busca BCK Migrados por Document Number
        /// </summary>
        /// <param name="documentNumber">ID do cliente</param>
        /// <returns>Lista BCKs Migrados</returns>
        Task<IEnumerable<BCKMigrados>?> GetBCKMigradosByDocumentNumberAsync(string documentNumber);

        /// <summary>
        /// Busca BCK Migrados por Document Number
        /// </summary>
        /// <param name="clientId"></param>
        /// <param name="documentNumber"></param>
        /// <returns></returns>
        Task<IEnumerable<BCKMigrados>?> GetBCKMigradosAsync(int clientId, string documentNumber);

        Task<BCKDto?> GetCurrentBCKAsync(int clientId);

        Task FinalizeBCKAsync(FinalizeBckRequestDto dto, int userID);
    }
}
