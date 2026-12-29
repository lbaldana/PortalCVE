using DataEntry.Application.DTOs;
using DataEntry.Identity.Application.Interfaces;
using DataEntry.Presentation.API.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DataEntry.Presentation.API.Controllers.Identity
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class UserSystemProfileController : ControllerBase
    {
        private readonly IUserSystemProfileService _service;

        public UserSystemProfileController(IUserSystemProfileService service)
        {
            _service = service ?? throw new ArgumentNullException(nameof(service));
        }

        [HttpGet("UserSystemProfileGetAll")]
        public async Task<ActionResult<IEnumerable<UserSystemProfileDto>>> GetAll()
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



        [HttpGet("UserSystemProfileByUser")]
        public async Task<ActionResult<IEnumerable<UserSystemProfileDto>>> GetAllByUser()
        {
            try
            {
                var userIdHeader = HttpContext.Request.Headers["X-User-Id"].FirstOrDefault();
                var userHost = HttpContext.Request.Headers["X-User-Host"].FirstOrDefault();

                if (!int.TryParse(userIdHeader, out int userId))
                {
                    return BadRequest("User ID inválido ou não informado no header.");
                }

                var entities = await _service.GetAllByUserWithInfoAsync(userId);
                return Ok(entities);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erro interno do servidor", detail = ex.Message });
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<UserSystemProfileDto>> GetById(int id)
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
        public async Task<ActionResult> Add(UserSystemProfileDto dto)
        {
            try
            {
                var result = await _service.AddAsync(dto);
                return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erro interno do servidor", detail = ex.Message });
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> Update(int id, UserSystemProfileDto dto)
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


