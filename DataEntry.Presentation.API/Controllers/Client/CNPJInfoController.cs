using DataEntry.Client.Application.DTOs;
using DataEntry.Client.Application.Interfaces;
using DataEntry.Shared.Common.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Linq.Expressions;

namespace DataEntry.Client.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class CNPJInfoController : ControllerBase
    {
        private readonly ICNPJInfoService _service;

        public CNPJInfoController(ICNPJInfoService service)
        {
            _service = service ?? throw new ArgumentNullException(nameof(service));
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<CNPJInfoDto>>> GetAll()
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


        [HttpGet("{Id}")]
        public async Task<ActionResult<CNPJInfoDto>> GetById(int Id)
        {
            try
            {
                var entity = await _service.GetByIdAsync(Id);
                if (entity == null)
                {
                    return NotFound(new { message = $"Entidade com ID '{Id}' não encontrada" });
                }
                return Ok(entity);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erro interno do servidor", detail = ex.Message });
            }
        }





        [HttpPost]
        public async Task<ActionResult> Add(CNPJInfoDto dto)
        {
            try
            {
                var result = await _service.AddAsync(dto);
                return CreatedAtAction(nameof(GetById), new { Id = result.Id }, result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erro interno do servidor", detail = ex.Message });
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> Update(int Id, CNPJInfoDto dto)
        {
            try
            {
                dto.Id = Id;
                await _service.UpdateAsync(dto);
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erro interno do servidor", detail = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int Id)
        {
            try
            {
                await _service.DeleteAsync(Id);
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erro interno do servidor", detail = ex.Message });
            }
        }
    }
}
