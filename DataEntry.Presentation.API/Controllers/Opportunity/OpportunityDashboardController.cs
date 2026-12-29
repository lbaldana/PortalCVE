
using DataEntry.Opportunity.Application.DTOs;
using DataEntry.Opportunity.Application.Interfaces;
using DataEntry.Shared.Common.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Linq.Expressions;
using System.Text.Json;

namespace DataEntry.Opportunity.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class OpportunityDashboardController : ControllerBase
    {
        private readonly IOpportunityDashboardService _service;

        public OpportunityDashboardController(IOpportunityDashboardService service)
        {
            _service = service ?? throw new ArgumentNullException(nameof(service));
        }

        [HttpGet("MyDashboard")]
        public async Task<ActionResult<IEnumerable<OpportunitySearchResultDto>>> MyDashboard(string? email, string? manager, string? opportunityId)
        {
            try
            {
                //TODO: falta campos para filtrar
                var entities = await _service.MyDashboard(email, manager, opportunityId);
                return Ok(entities);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erro interno do servidor", detail = ex.Message });
            }
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<OpportunityDashboardDto>>> GetAll()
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


        [HttpGet("GetAllWithRelationship")]
        public async Task<ActionResult<IEnumerable<OpportunityDashboardDto>>> GetAllWithRelationship()
        {
            try
            {
                var entities = await _service.GetAllWithRelationship(null, new string[] { "ClientData", "Details", "HoursForecast", "ManagementData", "Scope" });
                return Ok(entities);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erro interno do servidor", detail = ex.Message });
            }
        }




        [HttpGet("{OpportunityDashboardId}")]
        public async Task<ActionResult<OpportunityDashboardDto>> GetById(long OpportunityDashboardId)
        {
            try
            {
                var entity = await _service.GetByIdAsync(OpportunityDashboardId);
                if (entity == null)
                {
                    return NotFound(new { message = $"Entidade com ID '{OpportunityDashboardId}' não encontrada" });
                }
                return Ok(entity);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erro interno do servidor", detail = ex.Message });
            }
        }


        [HttpGet("GetByIdWithRelationship/{OpportunityDashboardId}")]
        public async Task<ActionResult<OpportunityDashboardDto>> GetByIdWithRelationship(int OpportunityDashboardId)
        {
            try
            {
                var entity = await _service.GetByIdAsync(OpportunityDashboardId);
                if (entity == null)
                {
                    return NotFound(new { message = $"Entidade com ID '{OpportunityDashboardId}' não encontrada" });
                }
                return Ok(entity);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erro interno do servidor", detail = ex.Message });
            }
        }




        [HttpPost]
        public async Task<ActionResult> Add(OpportunityDashboardDto dto)
        {
            try
            {
                var result = await _service.AddAsync(dto);
                return CreatedAtAction(nameof(GetById), new { OpportunityDashboardId = result.IdOppDashboardIX }, result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erro interno do servidor", detail = ex.Message });
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> Update(int IdOppDashboardIX, OpportunityDashboardDto dto)
        {
            try
            {
                dto.IdOppDashboardIX = IdOppDashboardIX;
                await _service.UpdateAsync(dto);
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erro interno do servidor", detail = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int OpportunityDashboardId)
        {
            try
            {
                await _service.DeleteAsync(OpportunityDashboardId);
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erro interno do servidor", detail = ex.Message });
            }
        }


        [HttpPost("SaveSRMid")]
        public async Task<ActionResult> SaveSRMid([FromBody] JsonElement body)
        {
            long idOppDashboardIX = body.GetProperty("idOppDashboardIX").GetInt64();
            string srmId = body.GetProperty("srmId").GetString();

            bool result = await _service.SaveSRMid(idOppDashboardIX, srmId);
            return Ok(result);
        }

        [HttpGet("GetAllManagers")]
        public async Task<ActionResult<IEnumerable<ManagerDto>>> GetAllManagers()
        {
            var managers = await _service.GetAllManagersAsync();

            return Ok(managers);
        }
    }
}
