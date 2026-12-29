//using DataEntry.Opportunity.Application.DTOs;
//using DataEntry.Opportunity.Application.Interfaces;
//using Microsoft.AspNetCore.Authorization;
//using Microsoft.AspNetCore.Mvc;

//namespace DataEntry.Opportunity.API.Controllers
//{
//    [ApiController]
//    [Route("api/[controller]")]
//    [Authorize]
//    public class OpportunityManagementDataController : ControllerBase
//    {
//        private readonly IOpportunityManagementDataService _service;

//        public OpportunityManagementDataController(IOpportunityManagementDataService service)
//        {
//            _service = service ?? throw new ArgumentNullException(nameof(service));
//        }

//        [HttpGet]
//        public async Task<ActionResult<IEnumerable<OpportunityManagementDataDto>>> GetAll()
//        {
//            try
//            {
//                var entities = await _service.GetAllAsync();
//                return Ok(entities);
//            }
//            catch (Exception ex)
//            {
//                return StatusCode(500, new { message = "Erro interno do servidor", detail = ex.Message });
//            }
//        }

//        [HttpGet("{id}")]
//        public async Task<ActionResult<OpportunityManagementDataDto>> GetById(int id)
//        {
//            try
//            {
//                var entity = await _service.GetByIdAsync(id);
//                if (entity == null)
//                {
//                    return NotFound(new { message = $"Entidade com ID '{id}' não encontrada" });
//                }
//                return Ok(entity);
//            }
//            catch (Exception ex)
//            {
//                return StatusCode(500, new { message = "Erro interno do servidor", detail = ex.Message });
//            }
//        }

//        [HttpPost]
//        public async Task<ActionResult> Add(OpportunityManagementDataDto dto)
//        {
//            try
//            {
//                var result = await _service.AddAsync(dto);
//                return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
//            }
//            catch (Exception ex)
//            {
//                return StatusCode(500, new { message = "Erro interno do servidor", detail = ex.Message });
//            }
//        }

//        [HttpPut("{id}")]
//        public async Task<ActionResult> Update(int id, OpportunityManagementDataDto dto)
//        {
//            try
//            {
//                dto.Id = id;
//                await _service.UpdateAsync(dto);
//                return NoContent();
//            }
//            catch (Exception ex)
//            {
//                return StatusCode(500, new { message = "Erro interno do servidor", detail = ex.Message });
//            }
//        }

//        [HttpDelete("{id}")]
//        public async Task<ActionResult> Delete(int id)
//        {
//            try
//            {
//                await _service.DeleteAsync(id);
//                return NoContent();
//            }
//            catch (Exception ex)
//            {
//                return StatusCode(500, new { message = "Erro interno do servidor", detail = ex.Message });
//            }
//        }
//    }
//}
