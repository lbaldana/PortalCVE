using DataEntry.Client.Application.DTOs;
using DataEntry.Client.Application.Interfaces;
using DataEntry.Client.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DataEntry.Presentation.Controllers.Client
{
    // Controller API
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class EconomicGroupController : ControllerBase
    {
        private readonly IEconomicGroupService _service;

        public EconomicGroupController(IEconomicGroupService service)
        {
            _service = service;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpGet("search")]
        [ProducesResponseType(typeof(EconomicGroupDto), 200)]
        [ProducesResponseType(typeof(ValidationProblemDetails), 400)]
        [ProducesResponseType(500)]
        public async Task<ActionResult<IEnumerable<EconomicGroupDto>>> SearchGroups([FromQuery] EconomicGroupSearchRequestDto request)
        {
            var groupList = await _service.SearchGroupsAsync(request.GroupCode, request.GroupName);

            if (groupList == null)
            {
                return NotFound(new { erro = true, mensagem = "Grupo não encontrado" });
            }

            return Ok(groupList);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var entity = await _service.GetByIdAsync(id);
            if (entity == null) return NotFound();
            return Ok(entity);
        }

        [HttpPost]
        public async Task<ActionResult> Add(EconomicGroup entity)
        {
            try
            {
                var result = await _service.AddEconomicGroupAsync(entity);
                return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erro interno do servidor", detail = ex.Message });
            }
        }


        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] EconomicGroup entity)
        {
            if (id != entity.Id) return BadRequest();
            await _service.UpdateAsync(entity);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _service.DeleteAsync(id);
            return NoContent();
        }
    }
}
