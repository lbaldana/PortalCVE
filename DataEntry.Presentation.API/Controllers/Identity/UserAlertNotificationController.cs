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
    public class UserAlertNotificationController : ControllerBase
    {
        private readonly IUserAlertNotificationService _service;

        public UserAlertNotificationController(IUserAlertNotificationService service)
        {
            _service = service ?? throw new ArgumentNullException(nameof(service));
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<UserAlertNotificationDto>>> GetAll()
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



        [HttpGet("byuser")]
        public async Task<ActionResult<IEnumerable<UserAlertNotificationDto>>> GetAllByUser()
        {
            try
            {
                var userIdHeader = HttpContext.Request.Headers["X-User-Id"].FirstOrDefault();
                var userHost = HttpContext.Request.Headers["X-User-Host"].FirstOrDefault();
                var profileIdHeader = HttpContext.Request.Headers["X-User-ProfileId"].FirstOrDefault();
                var profileName = HttpContext.Request.Headers["X-User-ProfileName"].FirstOrDefault();

                int userId = Convert.ToInt32(userIdHeader);
                int limit = 10;
                var entities = await _service.GetAllByUser(userId, limit);

//                entities = new List<UserAlertNotificationDto>
//{
//    new UserAlertNotificationDto
//    {
//        Id = 1,
//        Type = "Info",
//        Subject = "Atualização do Sistema",
//        Body = "O sistema será atualizado às 22h.",
//        Description = "Notificação sobre manutenção programada.",
//        CreatedDate = DateTime.Now.AddHours(-5),
//        ReadDate = null,
//        UserSenderId = 101,
//        UserRecipientId = 202,
//        UserSender = new UserDto { UserID = 101, Name = "Admin" },
//        UserRecipient = new UserDto { UserID = 202, Name = "Paulo Santos" }
//    },
//    new UserAlertNotificationDto
//    {
//        Id = 2,
//        Type = "Warning",
//        Subject = "Senha Expirada",
//        Body = "Sua senha expirou. Por favor, redefina-a.",
//        Description = "Alerta de segurança.",
//        CreatedDate = DateTime.Now.AddDays(-1),
//        ReadDate = DateTime.Now,
//        UserSenderId = 101,
//        UserRecipientId = 203,
//        UserSender = new UserDto { UserID = 101, Name = "Admin" },
//        UserRecipient = new UserDto { UserID = 203, Name = "Joana Lima" }
//    },
//    new UserAlertNotificationDto
//    {
//        Id = 3,
//        Type = "Alert",
//        Subject = "Acesso não autorizado",
//        Body = "Detectamos um acesso suspeito à sua conta.",
//        Description = "Verifique sua atividade recente.",
//        CreatedDate = DateTime.Now.AddMinutes(-30),
//        ReadDate = null,
//        UserSenderId = 101,
//        UserRecipientId = 204,
//        UserSender = new UserDto { UserID = 101, Name = "Admin" },
//        UserRecipient = new UserDto { UserID = 204, Name = "Carlos Souza" }
//    }
//};

                return Ok(entities);
                //return Ok(entities.Select(s => new { s.Id, s.Type, s.Subject, s.Body, s.Description, s.CreatedDate, s.ReadDate, s.UserSenderId, s.UserRecipientId }));
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erro interno do servidor", detail = ex.Message });
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<UserAlertNotificationDto>> GetById(int id)
        {
            try
            {
                var entity = await _service.GetByIdWithInfoAsync(id);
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
        public async Task<ActionResult> Add(UserAlertNotificationDto dto)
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


        //Fazer o MarkRead aqui no update
        [HttpPut("{id}")]
        public async Task<ActionResult> Update(int id, UserAlertNotificationDto dto)
        {
            try
            {
                await _service.UpdateAsync(dto);
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erro interno do servidor", detail = ex.Message });
            }
        }

        //Fazer o MarkRead aqui no update
        [HttpPut("markread/{id}")]
        public async Task<ActionResult> MarkAsRead(int id)
        {
            try
            {
                UserAlertNotificationDto dto = new UserAlertNotificationDto();
                dto.Id = id;
                //await _service.UpdateAsync(dto);
                await _service.MarkAsRead(dto);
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


