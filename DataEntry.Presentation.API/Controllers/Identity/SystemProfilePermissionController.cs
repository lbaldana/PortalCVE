using DataEntry.Application.DTOs;
using DataEntry.Identity.Application.Interfaces;
using DataEntry.Identity.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DataEntry.Presentation.API.Controllers.Identity
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class SystemProfilePermissionController : ControllerBase
    {
        private readonly ISystemProfilePermissionService _service;

        public SystemProfilePermissionController(ISystemProfilePermissionService service)
        {
            _service = service ?? throw new ArgumentNullException(nameof(service));
        }

        [HttpGet]

        public async Task<ActionResult<IEnumerable<SystemProfilePermissionDto>>> GetAll()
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

        [HttpGet("bysystemprofileid/{id}")]

        public async Task<ActionResult<IEnumerable<SystemProfilePermissionDto>>> GetPermissionsByProfile(int id)
        {
            try
            {
                var entities = await _service.GetBySystemProfileIdWithInfoAsync(id);
                return Ok(entities);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erro interno do servidor", detail = ex.Message });
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<SystemProfilePermissionDto>> GetById(int id)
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
        public async Task<ActionResult> Add(SystemProfilePermissionDto dto)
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

        [HttpPost("bulk-insert")]
        public async Task<ActionResult> AddRange(IEnumerable<SystemProfilePermissionDto> dtos)
        {
            try
            {
                var entities = dtos.Select(dto => new SystemProfilePermissionDto
                {
                    SystemProfileId = dto.SystemProfileId,
                    PermissionId = dto.PermissionId
                }).ToList();

                await _service.AddRangeAsync(entities);
                return Ok(entities);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erro interno do servidor", detail = ex.Message });
            }
        }


        [HttpPost("bulk-delete")]
        public async Task<ActionResult> DeleteRange(IEnumerable<SystemProfilePermissionDto> dtos)
        {
            try
            {
                //var entities = dtos.Select(dto => new SystemProfilePermissionDto
                //{
                //    SystemProfileId = dto.SystemProfile.Id,
                //    PermissionId = dto.Permission.Id
                //}).ToList();

                foreach (SystemProfilePermissionDto dto in dtos)
                {
                    await _service.DeleteAsync(dto.Id);
                }

                
                return Ok(dtos);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erro interno do servidor", detail = ex.Message });
            }
        }



        [HttpPut("{id}")]
        public async Task<ActionResult> Update(int id, SystemProfilePermissionDto dto)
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


