using DataEntry.Client.Application.DTOs;
using DataEntry.Client.Application.Interfaces;
using DataEntry.Client.Application.Services;
using DataEntry.Client.Domain.Entities;
using DataEntry.Presentation.API.Controllers.Client;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DataEntry.Presentation.Controllers.Client
{
    /// <summary>
    /// Controller para operações relacionadas BCK Approval History
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    [Authorize]
    public class BCKApprovalHistoryController : ControllerBase
    {
        private readonly IBCKApprovalHistoryService _service;

        public BCKApprovalHistoryController(
            IBCKApprovalHistoryService bckApprovalHistoryService)
        {
            _service = bckApprovalHistoryService ?? throw new ArgumentNullException(nameof(bckApprovalHistoryService));
        }

        [HttpPost]
        public async Task<ActionResult> Add(BCKApprovalHistory entity)
        {
            try
            {
                var result = await _service.AddAsync(entity);
                return CreatedAtAction(nameof(GetById), new { id = result.BCKApprovalHistoryId }, result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erro interno do servidor", detail = ex.Message });
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<BCKApprovalHistory>> GetById(int id)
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

        [HttpGet("isApproved")]
        [ProducesResponseType(typeof(bool), 200)]
        [ProducesResponseType(404)]
        [ProducesResponseType(500)]
        public async Task<ActionResult<bool>> isApproved(int clientId, int bckId)
        {
            try
            {
                // Retornar status dos pesquisados
                bool result = await _service.isApprovedAsync(clientId, bckId);

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erro interno ao retornar o resultado da aprovação dos pesquisados." });
            }
        }

    }
}
