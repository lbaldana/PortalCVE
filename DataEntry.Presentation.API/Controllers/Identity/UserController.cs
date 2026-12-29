using DataEntry.Application.DTOs;
using DataEntry.Client.Application.DTOs;
using DataEntry.Identity.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace DataEntry.Presentation.API.Controllers.Identity
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class UserController : ControllerBase
    {
        private readonly IUserService _service;
        private readonly ICurrentUserService _currentUserService;

        public UserController(IUserService service, ICurrentUserService currentUserService)
        {
            _service = service ?? throw new ArgumentNullException(nameof(service));
            _currentUserService = currentUserService ?? throw new ArgumentNullException(nameof(currentUserService));
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<UserDto>>> GetAll()
        {
            try
            {
                var entities = await _service.GetAllAsync();
                return Ok(entities);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erro interno do servidor", detail = ex.Message });
            }
        }


        [HttpGet("Search/{term}")]
        public async Task<ActionResult<IEnumerable<UserDto>>> Search(string term)
        {
            try
            {
                var entities = await _service.GetListAsync(u => u.Email.Contains(term) || u.Name.Contains(term));
                return Ok(entities);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erro interno do servidor", detail = ex.Message });
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<UserDto>> GetById(int id)
        {
            try
            {
                var entity = await _service.GetByIdAsync(id);
                if (entity == null)
                {
                    return NotFound(new { message = $"Entidade com ID '{id}' não encontrada" });
                }
                return Ok(entity);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erro interno do servidor", detail = ex.Message });
            }
        }

        [HttpPost]
        public async Task<ActionResult> Add(UserDto dto)
        {
            try
            {
                var result = await _service.AddAsync(dto);
                return CreatedAtAction(nameof(GetById), new { id = result.UserID }, result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erro interno do servidor", detail = ex.Message });
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> Update(int id, UserDto dto)
        {
            try
            {
                dto.UserID = id;
                await _service.UpdateAsync(dto);
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erro interno do servidor", detail = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            try
            {
                await _service.DeleteAsync(id);
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erro interno do servidor", detail = ex.Message });
            }
        }

        /// <summary>
        /// Obtém os papéis (roles) do usuário logado e metadados úteis (Function, Permissions)
        /// </summary>
        [HttpGet("me/roles")]
        public ActionResult GetMyRoles()
        {
            try
            {
                var user = HttpContext?.User;
                if (user?.Identity?.IsAuthenticated != true)
                {
                    return Unauthorized(new { message = "Usuário não autenticado" });
                }

                // Roles padrão (se houver de provedores externos)
                var roleClaims = user.Claims
                    .Where(c => c.Type == ClaimTypes.Role || c.Type.Equals("role", StringComparison.OrdinalIgnoreCase) || c.Type.Equals("roles", StringComparison.OrdinalIgnoreCase))
                    .SelectMany(c => c.Value.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .ToList();

                // Function (papel principal definido pelo sistema)
                var function = user.Claims.FirstOrDefault(c => c.Type.Equals("Function", StringComparison.OrdinalIgnoreCase))?.Value;
                if (!string.IsNullOrWhiteSpace(function))
                {
                    if (!roleClaims.Contains(function, StringComparer.OrdinalIgnoreCase))
                    {
                        roleClaims.Insert(0, function);
                    }
                }

                // Permissions para o frontend (JSON serializado em Program.cs)
                // Retornamos como string e o frontend decide se precisa parsear
                var permissionsRaw = user.Claims.FirstOrDefault(c => c.Type.Equals("Permissions", StringComparison.OrdinalIgnoreCase))?.Value;
                var hasAcceptedLastPrivacyPolicy = user.Claims.FirstOrDefault(c => c.Type.Equals("HasAcceptedLastPrivacyPolicy", StringComparison.OrdinalIgnoreCase))?.Value;
                var userId = user.Claims.FirstOrDefault(c => c.Type.Equals("UserID", StringComparison.OrdinalIgnoreCase))?.Value;

                // Fallback para desenvolvimento: se não houver roles nos claims, e estivermos no mock de dev, assume PMO
                if (roleClaims.Count == 0 && !_currentUserService.IsAuthenticated)
                {
                    roleClaims.Add("PMO");
                }

                var primaryRole = !string.IsNullOrWhiteSpace(function) ? function : roleClaims.FirstOrDefault() ?? "PMO";

                return Ok(new
                {
                    roles = roleClaims,
                    primaryRole,
                    function = function ?? string.Empty,
                    permissions = permissionsRaw,
                    userId,
                    hasAcceptedLastPrivacyPolicy
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erro interno do servidor", detail = ex.Message });
            }
        }

        /// <summary>
        /// Obtém todos os usuários ativos (isActive = true) para uso em dropdowns e seleção
        /// </summary>
        [HttpGet("active")]
        public async Task<ActionResult<IEnumerable<UserDto>>> GetActiveUsers()
        {
            try
            {
                var activeUsers = await _service.GetActiveUsersAsync();
                return Ok(activeUsers);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erro interno do servidor", detail = ex.Message });
            }
        }

        [HttpGet("current")]
        public IActionResult GetCurrentUser()
        {
            var userClaims = User.Claims.ToDictionary(c => c.Type, c => c.Value);
            
            return Ok(new
            {
                UserID = User.FindFirst("UserID")?.Value,
                Function = User.FindFirst("Function")?.Value,
                HasAcceptedLastPrivacyPolicy = User.FindFirst("HasAcceptedLastPrivacyPolicy")?.Value,
                Permissions = User.FindFirst("Permissions")?.Value,
                Email = User.FindFirst(ClaimTypes.Email)?.Value ?? User.FindFirst("preferred_username")?.Value
            });
        }

        [HttpGet("getAllByProfile/{systemProfileID}")]
        [ProducesResponseType(typeof(IEnumerable<UserDto>), 200)]
        [ProducesResponseType(typeof(ValidationProblemDetails), 400)]
        [ProducesResponseType(404)]
        [ProducesResponseType(500)]
        public async Task<ActionResult<IEnumerable<UserDto>>> GetAllByProfile(int systemProfileID)
        {
            try
            {
                var entities = await _service.GetAllByProfileAsync(systemProfileID);

                if (entities == null || !entities.Any())
                    return NotFound("Nenhum usuário encontrado para esse perfil.");

                return Ok(entities);
            }
            catch (Exception)
            {
                return StatusCode(500, new { message = "Erro interno do servidor" });
            }
        }
    }
}


