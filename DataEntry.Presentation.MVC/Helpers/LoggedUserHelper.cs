using DataEntry.Presentation.MVC.ViewModels;
using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;
using System;

namespace DataEntry.Presentation.MVC.Helpers
{
    public class LoggedUserHelper
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private ISession _session => _httpContextAccessor.HttpContext?.Session;

        public LoggedUserHelper(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        // Session keys
        private const string UserIdKey = "UserId";
        private const string EmailKey = "Email";
        private const string ProfileIdKey = "ProfileId";
        private const string ProfileNameKey = "ProfileName";
        private const string HasAcceptedPrivacyKey = "HasAcceptedLastPrivacyPolicy";
        private const string FrontendPermissionKey = "FrontendPermission";
        private const string MenuPermissionKey = "MenuPermission";

        // UserID
        public int UserId
        {
            get => int.TryParse(_session?.GetString(UserIdKey), out var id) ? id : 0;
            set => _session?.SetString(UserIdKey, value.ToString());
        }

        // Email
        public string Email
        {
            get => _session?.GetString(EmailKey) ?? string.Empty;
            set => _session?.SetString(EmailKey, value);
        }

        // ProfileId
        public int ProfileId
        {
            get => int.TryParse(_session?.GetString(ProfileIdKey), out var id) ? id : 0;
            set => _session?.SetString(ProfileIdKey, value.ToString());
        }

        // ProfileName
        public string ProfileName
        {
            get => _session?.GetString(ProfileNameKey) ?? string.Empty;
            set => _session?.SetString(ProfileNameKey, value);
        }

        // Política de privacidade
        public bool HasAcceptedLastPrivacyPolicy
        {
            get => bool.TryParse(_session?.GetString(HasAcceptedPrivacyKey), out var val) && val;
            set => _session?.SetString(HasAcceptedPrivacyKey, value.ToString());
        }


        // FrontendPermissionList
       public List<PermissionViewModel> FrontendPermissionList
        {
            get
            {
                var json = _session?.GetString(FrontendPermissionKey);
                if (string.IsNullOrEmpty(json))
                    return new List<PermissionViewModel>();

                return JsonConvert.DeserializeObject<List<PermissionViewModel>>(json) ?? new List<PermissionViewModel>();
            }
            set
            {
                if (value == null)
                {
                    _session?.Remove(FrontendPermissionKey);
                }
                else
                {
                    var json = JsonConvert.SerializeObject(value);
                    _session?.SetString(FrontendPermissionKey, json);
                }
            }
        }

        public List<PermissionViewModel> MenuPermissionList
        {
            get
            {
                var json = _session?.GetString(MenuPermissionKey);
                if (string.IsNullOrEmpty(json))
                    return new List<PermissionViewModel>();

                return JsonConvert.DeserializeObject<List<PermissionViewModel>>(json) ?? new List<PermissionViewModel>();
            }
            set
            {
                if (value == null)
                {
                    _session?.Remove(MenuPermissionKey);
                }
                else
                {
                    var json = JsonConvert.SerializeObject(value);
                    _session?.SetString(MenuPermissionKey, json);
                }
            }
        }

        // IP do usuário
        public string UserHost
        {
            get
            {
                var httpContext = _httpContextAccessor.HttpContext;

                if (httpContext == null)
                    return string.Empty;

                var headers = httpContext.Request.Headers;

                string ip = headers["X-RDWR-IP"].FirstOrDefault()
                            ?? headers["X-Forwarded-For"].FirstOrDefault()
                            ?? httpContext.Connection.RemoteIpAddress?.ToString();

                return ip ?? string.Empty;
            }
        }
    }
}
