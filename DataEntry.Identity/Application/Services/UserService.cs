using AutoMapper;
using DataEntry.Application.DTOs;
using DataEntry.Identity.Application.Interfaces;
using DataEntry.Identity.Domain.Entities;
using DataEntry.Identity.Domain.Services;
using DataEntry.Identity.Domain.ValueObjects;
using DataEntry.Shared.Common.Services;
using System.DirectoryServices.Protocols;
using System.Net;
using Microsoft.Extensions.Configuration;

namespace DataEntry.Identity.Application.Services
{
    public class UserService(
        IUserDomainService userDomainService,
        IMapper mapper
    ) : GenericApplicationService<User, UserDto, IUserDomainService>(userDomainService, mapper), IUserService
    {
        private readonly IConfiguration _configuration;

        public UserService(IUserDomainService userDomainService, IConfiguration configuration, IMapper mapper)
            : this(userDomainService, mapper) // chama o construtor primário
        {
            _configuration = configuration;
        }

        public UserDto GetByEmail(string email)
        {
            return _mapper.Map<UserDto>(_domainService.GetAllAsync().Result.Where(w => w.Email == email).FirstOrDefault());
        }

        /// <summary>
        /// Obtém todos os usuários ativos (isActive = true)
        /// </summary>
        public async Task<IEnumerable<UserDto>> GetActiveUsersAsync()
        {
            var activeUsers = await _domainService.GetActiveUsersAsync();
            return _mapper.Map<IEnumerable<UserDto>>(activeUsers);
        }

        public UserDto Authenticate(string email, string pass)
        {
            string ldapServer = "LDAP://atrame.deloitte.com";
            string domain = "atrame"; // ou o domínio correto da sua organização

            string username = email;
            if (username.Contains("@"))
                username = username.Substring(0, username.IndexOf("@"));

            string userPrincipalName = $"{domain}\\{username}";

            string simulateEnabled = _configuration.GetSection($"BasicAuth:SimulateEnabled").Value.ToString();
            string simulatePass = _configuration.GetSection($"BasicAuth:SimulatePass").Value.ToString();

            if (simulateEnabled.ToLower() == "true")
            {
                if (pass == simulatePass)
                {
                    return _mapper.Map<UserDto>(_domainService.GetAllAsync().Result.Where(w => w.Email == email).FirstOrDefault());
                }

            }
            else
            {

                try
                {
                    using (var connection = new LdapConnection(new LdapDirectoryIdentifier((string)null, false, false)))
                    {
                        connection.SessionOptions.ProtocolVersion = 3;
                        connection.AuthType = AuthType.Negotiate;

                        var credential = new NetworkCredential(email, pass);
                        connection.Bind(credential); // Tenta autenticar

                        return _mapper.Map<UserDto>(_domainService.GetAllAsync().Result.Where(w => w.Email == email).FirstOrDefault());
                    }
                }
                catch (LdapException)
                {

                }
            }


            return null; // Falha na autenticação
        }

        public async Task<IEnumerable<UserDto>> GetAllByProfileAsync(int systemProfileID)
        {
            var entities = await _domainService.GetAllByProfileAsync(systemProfileID);
            return _mapper.Map<IEnumerable<UserDto>>(entities);
        }
    }
}


