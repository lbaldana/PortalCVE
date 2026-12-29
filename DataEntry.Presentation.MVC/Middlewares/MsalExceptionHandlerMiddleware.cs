using Azure;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;

public class MsalExceptionHandlerMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<MsalExceptionHandlerMiddleware> _logger;

    public MsalExceptionHandlerMiddleware(RequestDelegate next, ILogger<MsalExceptionHandlerMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task Invoke(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro capturado no middleware MSAL");

            if (ex.Message.ToLower().Contains("msal"))
            {
                var isAjax = context.Request.Headers["X-Requested-With"] == "XMLHttpRequest";

                // 1. Limpa a sessão
                context.Session.Clear();

                // 2. Remove cookies de autenticação
                await context.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

                // 3. (Opcional) Limpar cookies adicionais, como MFA ou customizados
                context.Response.Cookies.Delete(".AspNetCore.Cookies"); // cookie padrão de auth

                if (isAjax)
                {
                    context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                    context.Response.ContentType = "application/json";
                    await context.Response.WriteAsync("{\"redirect\":\"/Account/Login?error=MsalAccessDeniedUserNotLogged\"}");
                }
                else
                {
                    context.Response.Redirect("/Account/Login?error=MsalAccessDeniedUserNotLogged");
                }

                context.Session.SetString("MsalError", ex.Message);
            }
            else
            {
                // Se não for exceção MSAL, relança para não ocultar erros
                throw;
            }
        }
    }
}
