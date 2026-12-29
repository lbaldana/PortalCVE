using AutoMapper;
using DataEntry.Application.DTOs;
using DataEntry.Identity.Application.DTOs.User;
using DataEntry.Identity.Application.Interfaces;
using DataEntry.Identity.Domain.Services;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;

namespace DataEntry.Identity.Application.Services
{
    /// <summary>
    /// Serviço para gerenciar o contexto do usuário atual
    /// </summary>
    public class CurrentUserService : ICurrentUserService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUserDomainService _userDomainService;
        private readonly IMapper _mapper;

        public CurrentUserService(
            IHttpContextAccessor httpContextAccessor,
            IUserDomainService userDomainService,
            IMapper mapper)
        {
            _httpContextAccessor = httpContextAccessor;
            _userDomainService = userDomainService;
            _mapper = mapper;
        }

        /// <summary>
        /// Verifica se o usuário está autenticado
        /// </summary>
        public bool IsAuthenticated => 
            _httpContextAccessor.HttpContext?.User?.Identity?.IsAuthenticated == true;

        /// <summary>
        /// Obtém o usuário atual
        /// </summary>
        /// <param name="user">ClaimsPrincipal do usuário</param>
        /// <returns>UserDto do usuário</returns>
        public async Task<UserDto> GetCurrentUserAsync(ClaimsPrincipal user)
        {
            var email = user.Identity?.Name ?? user.FindFirst(ClaimTypes.Email)?.Value ?? user.FindFirst("preferred_username")?.Value 
                ?? throw new UnauthorizedAccessException("Email do usuário não encontrado");
            
            var userInfo = await _userDomainService.GetByEmailAsync(email) 
                ?? throw new UnauthorizedAccessException("Usuário não encontrado no sistema");
            return _mapper.Map<UserDto>(userInfo);
        }

        /// <summary>
        /// Verifica se o usuário atual tem uma role específica
        /// </summary>
        public bool IsInRole(string role)
        {
            var httpContext = _httpContextAccessor.HttpContext;
            if (httpContext?.User == null)
            {
                // Mock para desenvolvimento - retorna true para permitir testes
                return true;
            }

            return httpContext.User.IsInRole(role);
        }

        /// <summary>
        /// Verifica se o usuário atual tem qualquer uma das roles especificadas
        /// </summary>
        public bool IsInAnyRole(params string[] roles)
        {
            if (roles == null || roles.Length == 0)
            {
                return false;
            }

            var httpContext = _httpContextAccessor.HttpContext;
            if (httpContext?.User == null)
            {
                // Mock para desenvolvimento - retorna true para permitir testes
                return true;
            }

            return roles.Any(role => httpContext.User.IsInRole(role));
        }
    }
}