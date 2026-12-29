using DataEntry.Application.DTOs;
using DataEntry.Identity.Application.DTOs.User;
using System.Security.Claims;

namespace DataEntry.Identity.Application.Interfaces
{
    /// <summary>
    /// Interface para serviço que gerencia o contexto do usuário atual
    /// </summary>
    public interface ICurrentUserService
    {

        /// <summary>
        /// Obtém informações completas do usuário atual
        /// </summary>
        /// <returns>Dados do usuário atual</returns>
        Task<UserDto> GetCurrentUserAsync(ClaimsPrincipal user);

        /// <summary>
        /// Verifica se o usuário atual tem uma role específica
        /// </summary>
        /// <param name="role">Nome da role</param>
        /// <returns>True se o usuário tem a role</returns>
        bool IsInRole(string role);

        /// <summary>
        /// Verifica se o usuário atual tem qualquer uma das roles especificadas
        /// </summary>
        /// <param name="roles">Lista de roles</param>
        /// <returns>True se o usuário tem pelo menos uma das roles</returns>
        bool IsInAnyRole(params string[] roles);

        /// <summary>
        /// Verifica se o usuário é autenticado
        /// </summary>
        /// <returns>True se autenticado</returns>
        bool IsAuthenticated { get; }
    }
}