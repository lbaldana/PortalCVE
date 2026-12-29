using DataEntry.Application.DTOs;
using DataEntry.Identity.Application.Interfaces;
using DataEntry.Shared.Common.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DataEntry.Presentation.API.Controllers.Identity
{
    /// <summary>
    /// Controller para tipos de documento
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    [Authorize]
    public class DocumentsTypeController : ControllerBase
    {
        private readonly IDocumentsTypeService _documentsTypeService;
        private readonly IDataEntryLogger<DocumentsTypeController> _logger;
        private readonly ICurrentUserService _currentUserService;

        public DocumentsTypeController(
            IDocumentsTypeService documentsTypeService,
            IDataEntryLogger<DocumentsTypeController> logger,
            ICurrentUserService currentUserService)
        {
            _documentsTypeService = documentsTypeService ?? throw new ArgumentNullException(nameof(documentsTypeService));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _currentUserService = currentUserService ?? throw new ArgumentNullException(nameof(currentUserService));
        }

        /// <summary>
        /// Busca todos os tipos de documento
        /// </summary>
        /// <returns>Lista de todos os tipos de documento</returns>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<DocumentsTypeDto>>> GetAll()
        {
            try
            {
                var user = await _currentUserService.GetCurrentUserAsync(User) ?? throw new UnauthorizedAccessException("Usuário não autenticado");
                
                _logger.LogUserAction("VIEW_ALL_DOCUMENT_TYPES", new { }, user.UserID.ToString());

                var entities = await _documentsTypeService.GetAllAsync();
                return Ok(entities);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao buscar todos os tipos de documento");
                return StatusCode(500, new { message = "Erro interno do servidor ao carregar tipos de documento" });
            }
        }

        /// <summary>
        /// Busca tipos de documento ativos
        /// </summary>
        /// <returns>Lista de tipos de documento ativos</returns>
        [HttpGet("active")]
        public async Task<ActionResult<IEnumerable<DocumentsTypeDto>>> GetActive()
        {
            try
            {
                var user = await _currentUserService.GetCurrentUserAsync(User) ?? throw new UnauthorizedAccessException("Usuário não autenticado");
                
                _logger.LogUserAction("VIEW_ACTIVE_DOCUMENT_TYPES", new { }, user.UserID.ToString());

                var entities = await _documentsTypeService.GetActiveDocumentTypesAsync();
                return Ok(entities);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao buscar tipos de documento ativos");
                return StatusCode(500, new { message = "Erro interno do servidor ao carregar tipos de documento ativos" });
            }
        }

        /// <summary>
        /// Busca tipos de documento para uso em formulários (apenas CPF, CNPJ, NIF)
        /// </summary>
        /// <returns>Lista de tipos de documento para formulários</returns>
        [HttpGet("form-options")]
        public async Task<ActionResult<IEnumerable<DocumentsTypeDto>>> GetFormOptions()
        {
            try
            {
                var user = await _currentUserService.GetCurrentUserAsync(User) ?? throw new UnauthorizedAccessException("Usuário não autenticado");
                
                _logger.LogUserAction("VIEW_FORM_DOCUMENT_TYPES", new { }, user.UserID.ToString());

                var entities = await _documentsTypeService.GetActiveDocumentTypesAsync();
                return Ok(entities);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao buscar tipos de documento para formulários");
                return StatusCode(500, new { message = "Erro interno do servidor ao carregar tipos de documento para formulários" });
            }
        }

        /// <summary>
        /// Busca tipo de documento por ID
        /// </summary>
        /// <param name="id">ID do tipo de documento</param>
        /// <returns>Tipo de documento encontrado</returns>
        [HttpGet("{id}")]
        public async Task<ActionResult<DocumentsTypeDto>> GetById(int id)
        {
            try
            {
                var user = await _currentUserService.GetCurrentUserAsync(User) ?? throw new UnauthorizedAccessException("Usuário não autenticado");
                
                _logger.LogUserAction("VIEW_DOCUMENT_TYPE_BY_ID", new { id }, user.UserID.ToString());

                var entity = await _documentsTypeService.GetByIdAsync(id);
                if (entity == null)
                {
                    return NotFound(new { message = $"Tipo de documento com ID '{id}' não encontrado" });
                }
                return Ok(entity);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao buscar tipo de documento por ID {Id}", id);
                return StatusCode(500, new { message = "Erro interno do servidor ao carregar tipo de documento" });
            }
        }

        /// <summary>
        /// Busca tipo de documento por código
        /// </summary>
        /// <param name="code">Código do tipo de documento</param>
        /// <returns>Tipo de documento encontrado</returns>
        [HttpGet("code/{code}")]
        public async Task<ActionResult<DocumentsTypeDto>> GetByCode(string code)
        {
            try
            {
                var user = await _currentUserService.GetCurrentUserAsync(User) ?? throw new UnauthorizedAccessException("Usuário não autenticado");
                
                _logger.LogUserAction("VIEW_DOCUMENT_TYPE_BY_CODE", new { code }, user.UserID.ToString());

                var entity = await _documentsTypeService.GetByCodeAsync(code);
                if (entity == null)
                {
                    return NotFound(new { message = $"Tipo de documento com código '{code}' não encontrado" });
                }
                return Ok(entity);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao buscar tipo de documento por código {Code}", code);
                return StatusCode(500, new { message = "Erro interno do servidor ao carregar tipo de documento" });
            }
        }

        /// <summary>
        /// Cria um novo tipo de documento
        /// </summary>
        /// <param name="dto">Dados do tipo de documento</param>
        /// <returns>Tipo de documento criado</returns>
        [HttpPost]
        public async Task<ActionResult> Add(DocumentsTypeDto dto)
        {
            try
            {
                var user = await _currentUserService.GetCurrentUserAsync(User) ?? throw new UnauthorizedAccessException("Usuário não autenticado");
                
                _logger.LogUserAction("CREATE_DOCUMENT_TYPE", dto, user.UserID.ToString());

                var result = await _documentsTypeService.AddAsync(dto);
                return CreatedAtAction(nameof(GetById), new { id = result.DocumentTypeID }, result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao criar tipo de documento");
                return StatusCode(500, new { message = "Erro interno do servidor ao criar tipo de documento" });
            }
        }

        /// <summary>
        /// Atualiza um tipo de documento existente
        /// </summary>
        /// <param name="id">ID do tipo de documento</param>
        /// <param name="dto">Dados atualizados do tipo de documento</param>
        /// <returns>Sem conteúdo</returns>
        [HttpPut("{id}")]
        public async Task<ActionResult> Update(int id, DocumentsTypeDto dto)
        {
            try
            {
                var user = await _currentUserService.GetCurrentUserAsync(User) ?? throw new UnauthorizedAccessException("Usuário não autenticado");
                
                _logger.LogUserAction("UPDATE_DOCUMENT_TYPE", new { id, dto }, user.UserID.ToString());

                dto.DocumentTypeID = id;
                await _documentsTypeService.UpdateAsync(dto);
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao atualizar tipo de documento {Id}", id);
                return StatusCode(500, new { message = "Erro interno do servidor ao atualizar tipo de documento" });
            }
        }

        /// <summary>
        /// Remove um tipo de documento
        /// </summary>
        /// <param name="id">ID do tipo de documento</param>
        /// <returns>Sem conteúdo</returns>
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            try
            {
                var user = await _currentUserService.GetCurrentUserAsync(User) ?? throw new UnauthorizedAccessException("Usuário não autenticado");
                
                _logger.LogUserAction("DELETE_DOCUMENT_TYPE", new { id }, user.UserID.ToString());

                await _documentsTypeService.DeleteAsync(id);
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao remover tipo de documento {Id}", id);
                return StatusCode(500, new { message = "Erro interno do servidor ao remover tipo de documento" });
            }
        }
    }
}
