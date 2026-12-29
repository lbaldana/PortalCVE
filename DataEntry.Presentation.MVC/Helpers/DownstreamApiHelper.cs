using Azure.Core;
using Microsoft.Identity.Web;
using System.Net.Http.Headers;
using System.Text.Json;

namespace DataEntry.Presentation.MVC.Helpers
{
    using System.Net.Http.Headers;
    using System.Text.Json;

    public class DownstreamApiHelper
    {
        private readonly ITokenAcquisition _tokenAcquisition;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _config;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public DownstreamApiHelper(
            ITokenAcquisition tokenAcquisition,
            IHttpClientFactory httpClientFactory,
            IConfiguration config,
            IHttpContextAccessor httpContextAccessor)
        {
            _tokenAcquisition = tokenAcquisition;
            _httpClientFactory = httpClientFactory;
            _config = config;
            _httpContextAccessor = httpContextAccessor;
        }

        public string UserHost
        {
            get
            {
                var httpContext = _httpContextAccessor.HttpContext;
                if (httpContext == null) return string.Empty;

                var headers = httpContext.Request.Headers;
                string ip = headers["X-RDWR-IP"].FirstOrDefault()
                            ?? headers["X-Forwarded-For"].FirstOrDefault()
                            ?? httpContext.Connection.RemoteIpAddress?.ToString();

                return ip ?? string.Empty;
            }
        }

        private async Task<HttpClient> CreateClientAsync()
        {
            var scopesSection = _config.GetSection("DownstreamApi:Scopes");
            string[] scopes = scopesSection.Exists()
                ? scopesSection.Get<string[]>()
                : new[] { "api://SEU-CLIENT-ID/.default" };

            var accessToken = await _tokenAcquisition.GetAccessTokenForUserAsync(scopes);

            var handler = new HttpClientHandler
            {
                ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true
            };

            var client = new HttpClient(handler);
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

            var httpContext = _httpContextAccessor.HttpContext;
            if (httpContext != null)
            {
                var session = httpContext.Session;
                var userId = session?.GetString("UserId");
                var profileName = session?.GetString("ProfileName");
                var profileId = session?.GetString("ProfileId");

                if (!string.IsNullOrEmpty(userId))
                {
                    client.DefaultRequestHeaders.Add("X-User-Id", userId);
                    client.DefaultRequestHeaders.Add("X-User-ProfileName", profileName ?? "");
                    client.DefaultRequestHeaders.Add("X-User-ProfileId", profileId ?? "");
                    client.DefaultRequestHeaders.Add("X-User-Host", UserHost);
                }
            }

            return client;
        }

        private async Task<HttpResponseMessage> HandleErrorResponseAsync(HttpResponseMessage response)
        {
            if (response.IsSuccessStatusCode)
                return response;

            var contentType = response.Content.Headers.ContentType?.MediaType ?? "text/plain";
            var content = await response.Content.ReadAsStringAsync();

            // Escreve o conteúdo de erro diretamente na resposta HTTP atual (para o navegador/client)
            var httpContext = _httpContextAccessor.HttpContext;
            if (httpContext != null)
            {
                httpContext.Response.StatusCode = (int)response.StatusCode;
                httpContext.Response.ContentType = contentType;
                await httpContext.Response.WriteAsync(content, System.Text.Encoding.UTF8);
            }

            // Ainda retorna um HttpResponseMessage (mantém compatibilidade)
            var newResponse = new HttpResponseMessage(response.StatusCode)
            {
                Content = new StringContent(content, System.Text.Encoding.UTF8, contentType),
                ReasonPhrase = response.ReasonPhrase
            };

            // Copia headers originais (opcional, mas útil)
            foreach (var header in response.Headers)
                newResponse.Headers.TryAddWithoutValidation(header.Key, header.Value);

            return newResponse;
        }


        public async Task<HttpResponseMessage> GetAsync(string relativePath)
        {
            var client = await CreateClientAsync();
            var baseUrl = _config["DownstreamApi:BaseUrl"];
            var response = await client.GetAsync($"{baseUrl}/{relativePath}");
            return await HandleErrorResponseAsync(response);
        }

        public async Task<HttpResponseMessage> PostAsync<T>(string relativePath, T body)
        {
            var client = await CreateClientAsync();
            var baseUrl = _config["DownstreamApi:BaseUrl"];
            var response = await client.PostAsJsonAsync($"{baseUrl}/{relativePath}", body);
            return await HandleErrorResponseAsync(response);
        }

        public async Task<HttpResponseMessage> PutAsync<T>(string relativePath, T body)
        {
            var client = await CreateClientAsync();
            var baseUrl = _config["DownstreamApi:BaseUrl"];
            var response = await client.PutAsJsonAsync($"{baseUrl}/{relativePath}", body);
            return await HandleErrorResponseAsync(response);
        }

        public async Task<HttpResponseMessage> DeleteAsync(string relativePath)
        {
            var client = await CreateClientAsync();
            var baseUrl = _config["DownstreamApi:BaseUrl"];
            var response = await client.DeleteAsync($"{baseUrl}/{relativePath}");
            return await HandleErrorResponseAsync(response);
        }
    }




}
