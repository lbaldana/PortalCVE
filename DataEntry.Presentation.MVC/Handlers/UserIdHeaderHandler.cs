
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;


namespace DataEntry.Presentation.MVC.Handlers
{
    public class UserIdHeaderHandler : DelegatingHandler
    {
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

        private readonly IHttpContextAccessor _httpContextAccessor;

        public UserIdHeaderHandler(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }


        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var userId = _httpContextAccessor.HttpContext?.Session?.GetString("UserId");
            var profileName = _httpContextAccessor.HttpContext?.Session?.GetString("ProfileName");
            var profileId = _httpContextAccessor.HttpContext?.Session?.GetString("ProfileId");
            if (!string.IsNullOrEmpty(userId))
            {
                request.Headers.Add("X-User-Id", userId);
                request.Headers.Add("X-User-ProfileName", profileName);
                request.Headers.Add("X-User-ProfileId", profileId);
                request.Headers.Add("X-User-Host", UserHost);
            }

            return await base.SendAsync(request, cancellationToken);
        }

    }

}
