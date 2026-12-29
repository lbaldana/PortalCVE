using DataEntry.Application.DTOs;
using DataEntry.Identity.Application.Interfaces;
using DataEntry.Identity.Application.Services;
using DataEntry.Identity.Domain.Entities;
using DataEntry.Presentation.API.Extensions;
using DataEntry.Shared.Common.Interfaces;
using DataEntry.Shared.Common.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Security.Claims;

namespace DataEntry.Presentation.API.Controllers.Authentication
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {

        private readonly IUserPrivacyPolicyAcceptService _userPrivacyPolicyAcceptService;
        private readonly IUserService _userService;
        private readonly IUserSystemProfileService _userSystemProfileService;
        private readonly ISystemProfileService _systemProfileService;
        public AuthController(IUserPrivacyPolicyAcceptService userPrivacyPolicyAcceptService, IUserService userService, IUserSystemProfileService userSystemProfileService, ISystemProfileService systemProfileService)
        {
            _userPrivacyPolicyAcceptService = userPrivacyPolicyAcceptService;
            _userService = userService;
            _userSystemProfileService = userSystemProfileService;
            _systemProfileService = systemProfileService;
        }

        [HttpGet("validate")]
        [Authorize]
        public IActionResult ValidateUser()
        {
            var userIdHeader = HttpContext.Request.Headers["X-User-Id"].FirstOrDefault();
            var userHost = HttpContext.Request.Headers["X-User-Host"].FirstOrDefault();
            var profileIdHeader = HttpContext.Request.Headers["X-User-ProfileId"].FirstOrDefault();
            var profileName = HttpContext.Request.Headers["X-User-ProfileName"].FirstOrDefault();
            int.TryParse(userIdHeader, out int userId);
            int.TryParse(profileIdHeader, out int profileId);

            if (userId == 0)
            {
                string Email = User.Identity.Name;
                UserDto user = _userService.GetByEmail(Email);
                userId = (user != null) ? user.UserID : 0;
            }

            if (userId > 0)
            {
                var claims = User.Claims.Select(c => new { c.Type, c.Value });
                bool hasAcceptedLastPrivacyPolicy = _userPrivacyPolicyAcceptService.HasAcceptedLastPrivacyPolicy(userId).Result;//Convert.ToBoolean(User.Claims.FirstOrDefault(c => c.Type == "HasAcceptedLastPrivacyPolicy")?.Value);
                List<PermissionDto> frontendPermission = _userSystemProfileService.GetPermissionListByUser(userId, "frontend").ToList();
                List<PermissionDto> menuPermission = new List<PermissionDto>();
                if (profileId > 0)
                {
                    frontendPermission = _userSystemProfileService.GetPermissionListByUser(userId, "frontend", profileId).ToList();
                    menuPermission = _userSystemProfileService.GetPermissionListByUser(userId, "menu", profileId).ToList();
                }
                return Ok(new
                {
                    Authenticated = true,
                    UserID = userId,
                    HasAcceptedLastPrivacyPolicy = hasAcceptedLastPrivacyPolicy,
                    ProfileId = profileId,
                    ProfileName = profileName,
                    FrontendPermissionList = frontendPermission,
                    MenuPermissionList = menuPermission,
                    Claims = claims
                });
            }
            else
            {

                return Ok(new
                {
                    Authenticated = false,
                    Message = "User not found in database."
                });
            }
        }


        [Authorize(Roles = "Admin")]
        [HttpGet("Encrypt")]
        public IActionResult ConnectionString(string connection)
        {
            return Content(new CryptUtil().EncryptToDecrypt(connection));
        }

    }
}
