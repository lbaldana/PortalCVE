using DataEntry.Application.DTOs;
using DataEntry.Identity.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DataEntry.Presentation.API.Controllers.Identity
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class UserPrivacyPolicyAcceptController : ControllerBase
    {
        private readonly IUserPrivacyPolicyAcceptService _service;
        

        public UserPrivacyPolicyAcceptController(IUserPrivacyPolicyAcceptService service)
        {
            _service = service ?? throw new ArgumentNullException(nameof(service));
        }

        [HttpGet]

        public async Task<ActionResult<IEnumerable<UserPrivacyPolicyAcceptDto>>> GetAll()
        {
            try
            {
                var entities = await _service.GetAllWithInfoAsync();
                return Ok(entities);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erro interno do servidor", detail = ex.Message });
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<UserPrivacyPolicyAcceptDto>> GetById(int id)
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
        public async Task<ActionResult> Add(int privacyPolicyId)
        {
            try
            {
                // Pega o UserId do header
                var userIdHeader = HttpContext.Request.Headers["X-User-Id"].FirstOrDefault();
                var userHost = HttpContext.Request.Headers["X-User-Host"].FirstOrDefault();

                if (!int.TryParse(userIdHeader, out int userId))
                {
                    return BadRequest("User ID inválido ou não informado no header.");
                }

                UserPrivacyPolicyAcceptDto dto = new UserPrivacyPolicyAcceptDto
                {
                    UserHost = userHost,
                    UserId = userId,
                    AcceptDate = DateTime.Now,
                    PrivacyPolicyId = privacyPolicyId
                };

                var result = await _service.AddAsync(dto);
                return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erro interno do servidor", detail = ex.Message });
            }
        }


        [HttpPut("{id}")]
        public async Task<ActionResult> Update(int id, UserPrivacyPolicyAcceptDto dto)
        {
            try
            {
                dto.Id = id;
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
    }
}



