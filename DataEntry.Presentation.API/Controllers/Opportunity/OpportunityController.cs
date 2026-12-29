
using DataEntry.Opportunity.Application.DTOs;
using DataEntry.Opportunity.Application.Interfaces;
using DataEntry.Shared.Common.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Linq.Expressions;

namespace DataEntry.Opportunity.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class OpportunityController : ControllerBase
    {
        private readonly IOpportunityService _service;

        public OpportunityController(IOpportunityService service)
        {
            _service = service ?? throw new ArgumentNullException(nameof(service));
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<OpportunityDto>>> GetAll()
        {
            try
            {
                var entities = await _service.GetAllAsync(1000);
                return Ok(entities);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erro interno do servidor", detail = ex.Message });
            }
        }


        //documentType={model.DocumentType}&documentNumber={model.DocumentNumber}&clientName={model.EntityName}&OpportunityId={model.OpportunityId}&Engagement={model.Engagement}";
        [HttpGet("Search")]
        public async Task<ActionResult<IEnumerable<OpportunitySearchResultDto>>> Search(string? email, string? documentType, string? documentNumber, string? clientName, string? OpportunityId, string? Engagement)
        {
            try
            {
                //TODO: falta campos para filtrar
                var entities = await _service.SearchMyOpportunities(email, documentNumber, clientName, OpportunityId, Engagement);
                return Ok(entities);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erro interno do servidor", detail = ex.Message });
            }
        }


        [HttpGet("GetAllWithRelationship")]
        public async Task<ActionResult<IEnumerable<OpportunityDto>>> GetAllWithRelationship()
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




        [HttpGet("{OpportunityId}")]
        public async Task<ActionResult<OpportunityDto>> GetById(int OpportunityId)
        {
            try
            {
                var entity = await _service.GetByIdAsync(OpportunityId);
                if (entity == null)
                {
                    return NotFound(new { message = $"Entidade com ID '{OpportunityId}' não encontrada" });
                }
                return Ok(entity);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erro interno do servidor", detail = ex.Message });
            }
        }


        [HttpGet("GetByIdWithRelationship/{OpportunityId}")]
        public async Task<ActionResult<OpportunityDto>> GetByIdWithRelationship(int OpportunityId)
        {
            try
            {
                var entity = await _service.GetByIdAsync(OpportunityId);
                if (entity == null)
                {
                    return NotFound(new { message = $"Entidade com ID '{OpportunityId}' não encontrada" });
                }
                return Ok(entity);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erro interno do servidor", detail = ex.Message });
            }
        }




        [HttpPost]
        public async Task<ActionResult> Add(OpportunityDto dto)
        {
            try
            {
                var result = await _service.AddAsync(dto);
                return CreatedAtAction(nameof(GetById), new { OpportunityId = result.OpportunityId }, result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erro interno do servidor", detail = ex.Message });
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> Update(int OpportunityId, OpportunityDto dto)
        {
            try
            {
                dto.OpportunityId = OpportunityId;
                await _service.UpdateAsync(dto);
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erro interno do servidor", detail = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int OpportunityId)
        {
            try
            {
                await _service.DeleteAsync(OpportunityId);
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erro interno do servidor", detail = ex.Message });
            }
        }



        
    }
}
