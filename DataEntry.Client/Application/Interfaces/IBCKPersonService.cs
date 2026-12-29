using DataEntry.Client.Application.DTOs;

namespace DataEntry.Client.Application.Interfaces
{
    /// <summary>
    /// Interface do serviço de aplicação para pessoas BCK (Background Check)
    /// </summary>
    public interface IBCKPersonService
    {
        /// <summary>
        /// Busca pessoa por número de documento
        /// </summary>
        /// <param name="documentNumber">Número do documento</param>
        /// <param name="documentTypeId">Tipo do documento (opcional)</param>
        /// <returns>Dados da pessoa se encontrada</returns>
        Task<PersonDto?> SearchPersonByDocumentAsync(string documentNumber, int? documentTypeId = null);

        /// <summary>
        /// Cria uma nova pessoa no sistema
        /// </summary>
        /// <param name="personDto">Dados da pessoa a ser criada</param>
        /// <returns>Pessoa criada com sucesso</returns>
        Task<BCKPersonDto> CreatePersonAsync(CreateBCKPersonDto personDto);

        /// <summary>
        /// Cria uma nova pessoa BCK associada a um cliente
        /// </summary>
        /// <param name="bckPersonDto">Dados da pessoa BCK a ser criada</param>
        /// <returns>Pessoa BCK criada com sucesso</returns>
        Task<BCKPersonDto> CreateBCKPersonAsync(CreateBCKPersonDto bckPersonDto);

        /// <summary>
        /// Desativa uma pessoa BCK
        /// </summary>
        /// <param name="bckPersonId">ID da pessoa BCK a ser desativada</param>
        /// <returns>Task</returns>
        Task DeactivateBCKPersonAsync(int bckPersonId);

        /// <summary>
        /// Remove uma pessoa BCK permanentemente
        /// </summary>
        /// <param name="bckPersonId">ID da pessoa BCK a ser removida</param>
        /// <returns>Task</returns>
        Task DeleteBCKPersonAsync(int bckPersonId);

        /// <summary>
        /// Busca executivos de um cliente específico
        /// </summary>
        /// <param name="clientId">ID do cliente</param>
        /// <returns>Lista de executivos do cliente</returns>
        Task<IEnumerable<BCKPersonDto>> GetClientExecutivesAsync(int clientId);

        /// <summary>
        /// Salva um executivo para um cliente
        /// </summary>
        /// <param name="executiveDto">Dados do executivo</param>
        /// <returns>Executivo salvo</returns>
        Task<BCKPersonDto> SaveClientExecutiveAsync(CreateBCKPersonDto executiveDto);

        /// <summary>
        /// Atualiza um executivo existente de um cliente
        /// </summary>
        /// <param name="executiveDto">Dados atualizados do executivo</param>
        /// <returns>Executivo atualizado</returns>
        Task<BCKPersonDto> UpdateClientExecutiveAsync(BCKPersonDto executiveDto);

        /// <summary>
        /// Cria novos contatos para uma pessoa
        /// </summary>
        /// <param name="personId">ID da pessoa</param>
        /// <param name="contacts">Lista de contatos a serem criados</param>
        /// <returns>Lista de contatos criados</returns>
        Task<IEnumerable<PersonContactDto>> CreatePersonContactsAsync(int personId, IEnumerable<CreatePersonContactDto> contacts);
    }
}
