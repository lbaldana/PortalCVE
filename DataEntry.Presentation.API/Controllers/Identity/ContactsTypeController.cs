using DataEntry.Application.DTOs;
using DataEntry.Identity.Application.Interfaces;
using DataEntry.Shared.Common.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DataEntry.Presentation.API.Controllers.Identity
{
    /// <summary>
    /// Controller para tipos de contato
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    [Authorize]
    public class ContactsTypeController(
        IContactsTypeService contactsTypeService,
        IDataEntryLogger<ContactsTypeController> logger,
        ICurrentUserService currentUserService) : ControllerBase
    {
        private readonly IContactsTypeService _contactsTypeService = contactsTypeService ?? throw new ArgumentNullException(nameof(contactsTypeService));
        private readonly IDataEntryLogger<ContactsTypeController> _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        private readonly ICurrentUserService _currentUserService = currentUserService ?? throw new ArgumentNullException(nameof(currentUserService));

        /// <summary>
        /// Busca todos os tipos de contato
        /// </summary>
        /// <returns>Lista de todos os tipos de contato</returns>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ContactsTypeDto>>> GetAll()
        {
            try
            {
                var user = await _currentUserService.GetCurrentUserAsync(User) ?? throw new UnauthorizedAccessException("Usuário não autenticado");
                
                _logger.LogUserAction("VIEW_ALL_CONTACT_TYPES", new { }, user.UserID.ToString());

                var entities = await _contactsTypeService.GetAllAsync();
                return Ok(entities);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao buscar todos os tipos de contato");
                return StatusCode(500, new { message = "Erro interno do servidor ao carregar tipos de contato" });
            }
        }

        /// <summary>
        /// Busca tipos de contato ativos
        /// </summary>
        /// <returns>Lista de tipos de contato ativos</returns>
        [HttpGet("active")]
        public async Task<ActionResult<IEnumerable<ContactsTypeDto>>> GetActive()
        {
            try
            {
                var user = await _currentUserService.GetCurrentUserAsync(User) ?? throw new UnauthorizedAccessException("Usuário não autenticado");
                
                _logger.LogUserAction("VIEW_ACTIVE_CONTACT_TYPES", new { }, user.UserID.ToString());

                var entities = await _contactsTypeService.GetActiveContactsTypesAsync();
                return Ok(entities);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao buscar tipos de contato ativos");
                return StatusCode(500, new { message = "Erro interno do servidor ao carregar tipos de contato ativos" });
            }
        }

        /// <summary>
        /// Busca tipos de contato para uso em formulários
        /// </summary>
        /// <returns>Lista de tipos de contato para formulários</returns>
        [HttpGet("form-options")]
        public async Task<ActionResult<IEnumerable<ContactsTypeDto>>> GetFormOptions()
        {
            try
            {
                var user = await _currentUserService.GetCurrentUserAsync(User) ?? throw new UnauthorizedAccessException("Usuário não autenticado");
                
                _logger.LogUserAction("VIEW_FORM_CONTACT_TYPES", new { }, user.UserID.ToString());

                var entities = await _contactsTypeService.GetActiveContactsTypesAsync();
                return Ok(entities);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao buscar tipos de contato para formulários");
                return StatusCode(500, new { message = "Erro interno do servidor ao carregar tipos de contato para formulários" });
            }
        }

        /// <summary>
        /// Busca tipo de contato por ID
        /// </summary>
        /// <param name="id">ID do tipo de contato</param>
        /// <returns>Tipo de contato encontrado</returns>
        [HttpGet("{id}")]
        public async Task<ActionResult<ContactsTypeDto>> GetById(int id)
        {
            try
            {
                var user = await _currentUserService.GetCurrentUserAsync(User) ?? throw new UnauthorizedAccessException("Usuário não autenticado");
                
                _logger.LogUserAction("VIEW_CONTACT_TYPE_BY_ID", new { id }, user.UserID.ToString());

                var entity = await _contactsTypeService.GetByIdAsync(id);
                if (entity == null)
                {
                    return NotFound(new { message = $"Tipo de contato com ID '{id}' não encontrado" });
                }
                return Ok(entity);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao buscar tipo de contato por ID {Id}", id);
                return StatusCode(500, new { message = "Erro interno do servidor ao carregar tipo de contato" });
            }
        }

        /// <summary>
        /// Busca tipo de contato por código
        /// </summary>
        /// <param name="code">Código do tipo de contato</param>
        /// <returns>Tipo de contato encontrado</returns>
        [HttpGet("code/{code}")]
        public async Task<ActionResult<ContactsTypeDto>> GetByCode(string code)
        {
            try
            {
                var user = await _currentUserService.GetCurrentUserAsync(User) ?? throw new UnauthorizedAccessException("Usuário não autenticado");
                
                _logger.LogUserAction("VIEW_CONTACT_TYPE_BY_CODE", new { code }, user.UserID.ToString());

                var entity = await _contactsTypeService.GetByCodeAsync(code);
                if (entity == null)
                {
                    return NotFound(new { message = $"Tipo de contato com código '{code}' não encontrado" });
                }
                return Ok(entity);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao buscar tipo de contato por código {Code}", code);
                return StatusCode(500, new { message = "Erro interno do servidor ao carregar tipo de contato" });
            }
        }

        /// <summary>
        /// Cria um novo tipo de contato
        /// </summary>
        /// <param name="dto">Dados do tipo de contato</param>
        /// <returns>Tipo de contato criado</returns>
        [HttpPost]
        public async Task<ActionResult> Add(ContactsTypeDto dto)
        {
            try
            {
                var user = await _currentUserService.GetCurrentUserAsync(User) ?? throw new UnauthorizedAccessException("Usuário não autenticado");
                
                _logger.LogUserAction("CREATE_CONTACT_TYPE", dto, user.UserID.ToString());

                var result = await _contactsTypeService.AddAsync(dto);
                return CreatedAtAction(nameof(GetById), new { id = result.ContactsTypeID }, result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao criar tipo de contato");
                return StatusCode(500, new { message = "Erro interno do servidor ao criar tipo de contato" });
            }
        }

        /// <summary>
        /// Atualiza um tipo de contato existente
        /// </summary>
        /// <param name="id">ID do tipo de contato</param>
        /// <param name="dto">Dados atualizados do tipo de contato</param>
        /// <returns>Sem conteúdo</returns>
        [HttpPut("{id}")]
        public async Task<ActionResult> Update(int id, ContactsTypeDto dto)
        {
            try
            {
                var user = await _currentUserService.GetCurrentUserAsync(User) ?? throw new UnauthorizedAccessException("Usuário não autenticado");
                
                _logger.LogUserAction("UPDATE_CONTACT_TYPE", new { id, dto }, user.UserID.ToString());

                dto.ContactsTypeID = id;
                await _contactsTypeService.UpdateAsync(dto);
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao atualizar tipo de contato {Id}", id);
                return StatusCode(500, new { message = "Erro interno do servidor ao atualizar tipo de contato" });
            }
        }

        /// <summary>
        /// Remove um tipo de contato
        /// </summary>
        /// <param name="id">ID do tipo de contato</param>
        /// <returns>Sem conteúdo</returns>
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            try
            {
                var user = await _currentUserService.GetCurrentUserAsync(User) ?? throw new UnauthorizedAccessException("Usuário não autenticado");
                
                _logger.LogUserAction("DELETE_CONTACT_TYPE", new { id }, user.UserID.ToString());

                await _contactsTypeService.DeleteAsync(id);
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao remover tipo de contato {Id}", id);
                return StatusCode(500, new { message = "Erro interno do servidor ao remover tipo de contato" });
            }
        }
    }
}
