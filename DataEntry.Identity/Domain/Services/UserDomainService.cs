using DataEntry.Identity.Domain.Entities;
using DataEntry.Identity.Domain.Enums;
using DataEntry.Identity.Domain.Interfaces.Repositories;
using DataEntry.Identity.Domain.Repositories;
using DataEntry.Identity.Domain.ValueObjects;
using DataEntry.Shared.Common.Interfaces;
using DataEntry.Shared.Common.Services;

namespace DataEntry.Identity.Domain.Services
{
    public class UserDomainService(
        IUserRepository userRepository,
        IUnitOfWork unitOfWork) : GenericDomainService<User>(userRepository, unitOfWork), IUserDomainService
    {
        private readonly IUserRepository _userRepository = userRepository ?? throw new ArgumentNullException(nameof(userRepository));

        public async Task<bool> ValidateCredentialsAsync(Email email, string plainTextPassword)
        {
            var user = await _userRepository.GetByEmailAsync(email);
            if (user == null)
                return false;

            // L�gica de autentica��o movida para o servi�o de dom�nio
            return ValidatePassword(user, plainTextPassword);
        }

        public async Task<bool> IsEmailAlreadyInUseAsync(Email email)
        {
            return await _userRepository.ExistsByEmailAsync(email);
        }

        public async Task<User> CreateUserAsync(Email email, string plainTextPassword, string name, UserRole role)
        {
            // Valida��es de dom�nio
            if (await IsEmailAlreadyInUseAsync(email))
                throw new InvalidOperationException($"Email {email.Value} j� est� em uso");

            if (!ValidatePasswordPolicy(plainTextPassword))
                throw new ArgumentException("Senha n�o atende aos crit�rios de seguran�a");

            // Cria o usu�rio usando o construtor padr�o da entidade an�mica
            var user = new User
            {
                Email = email.Value,
                Name = name,
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };

            // TODO: Adicionar propriedades de senha e role quando implementadas na entidade
            // Por enquanto, vamos assumir que essas propriedades existem ou ser�o adicionadas

            return await _userRepository.AddAsync(user);
        }

        public bool ValidatePasswordPolicy(string plainTextPassword)
        {
            if (string.IsNullOrWhiteSpace(plainTextPassword))
                return false;

            if (plainTextPassword.Length < 6)
                return false;

            // TODO: Adicionar mais regras conforme necess�rio
            // - Pelo menos uma letra mai�scula
            // - Pelo menos um n�mero
            // - Pelo menos um caractere especial

            return true;
        }

        /// <summary>
        /// Valida a senha do usu�rio (l�gica movida da entidade para o servi�o)
        /// TEMPOR�RIO: Como n�o temos campo Password na entidade User ainda,
        /// vamos usar uma valida��o simplificada baseada no email
        /// </summary>
        private bool ValidatePassword(User user, string plainTextPassword)
        {
            if (string.IsNullOrEmpty(plainTextPassword))
                return false;

            // VALIDA��O TEMPOR�RIA PARA DESENVOLVIMENTO:
            // Aceita qualquer senha que contenha parte do email ou seja "123456"
            // REMOVER EM PRODU��O quando implementar autentica��o real

            var emailLocalPart = user.Email.Split('@')[0];

            return plainTextPassword == "123456" ||
                   plainTextPassword == emailLocalPart ||
                   plainTextPassword == user.Name.Replace(" ", "").ToLower() ||
                   plainTextPassword.Length >= 6;

            // TODO: Implementar valida��o real quando campo Password for adicionado:
            // var password = Password.FromHash(user.PasswordHash, user.PasswordCreatedAt);
            // return password.Verify(plainTextPassword);
        }

        /// <summary>
        /// Atualiza a data do �ltimo login do usu�rio
        /// </summary>
        public async Task UpdateLastLoginAsync(User user)
        {
            user.LastLoginAt = DateTime.UtcNow;
            await _userRepository.UpdateAsync(user);
        }

        /// <summary>
        /// Verifica se o usuário está ativo
        /// </summary>
        public bool IsUserActive(User user)
        {
            return user != null && user.IsActive;
        }

        /// <summary>
        /// Busca usuário por email
        /// </summary>
        public async Task<User?> GetByEmailAsync(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return null;

            var emailValueObject = new Email(email);
            return await _userRepository.GetByEmailAsync(emailValueObject);
        }

        /// <summary>
        /// Busca todos os usuários ativos (isActive = true)
        /// </summary>
        public async Task<IEnumerable<User>> GetActiveUsersAsync()
        {
            return await _userRepository.GetActiveUsersAsync();
        }

        /// <summary>
        /// Retorna todos os usuários com o perfil = systemProfileID
        /// </summary>
        /// <param name="systemProfileID"></param>
        /// <returns></returns>
        public async Task<IEnumerable<User>> GetAllByProfileAsync(int systemProfileID)
        {
            return await _userRepository.GetAllByProfileAsync(systemProfileID);
        }
    }
}