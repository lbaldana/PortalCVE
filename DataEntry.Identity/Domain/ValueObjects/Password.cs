//using System.Security.Cryptography;
//using System.Text;

//namespace DataEntry.Identity.Domain.ValueObjects
//{
//    public class Password : IEquatable<Password>
//    {
//        public string HashedValue { get; private set; }
//        public DateTime CreatedAt { get; private set; }

//        private Password(string hashedValue, DateTime createdAt)
//        {
//            HashedValue = hashedValue;
//            CreatedAt = createdAt;
//        }

//        /// <summary>
//        /// Cria uma nova senha a partir do texto plano
//        /// </summary>
//        public static Password Create(string plainTextPassword)
//        {
//            if (string.IsNullOrWhiteSpace(plainTextPassword))
//                throw new ArgumentException("Senha não pode ser vazia", nameof(plainTextPassword));

//            if (plainTextPassword.Length < 6)
//                throw new ArgumentException("Senha deve ter pelo menos 6 caracteres", nameof(plainTextPassword));

//            var hashedValue = HashPassword(plainTextPassword);
//            return new Password(hashedValue, DateTime.UtcNow);
//        }

//        /// <summary>
//        /// Restaura senha do banco de dados
//        /// </summary>
//        public static Password FromHash(string hashedValue, DateTime createdAt)
//        {
//            return new Password(hashedValue, createdAt);
//        }

//        /// <summary>
//        /// Verifica se a senha em texto plano confere com o hash
//        /// </summary>
//        public bool Verify(string plainTextPassword)
//        {
//            if (string.IsNullOrEmpty(plainTextPassword))
//                return false;

//            var inputHash = HashPassword(plainTextPassword);
//            return HashedValue == inputHash;
//        }

//        /// <summary>
//        /// Verifica se a senha atende aos critérios de complexidade
//        /// </summary>
//        public bool MeetsComplexityRequirements(string plainText)
//        {
//            if (plainText.Length < 6) return false;
            
//            // TODO: Adicionar mais regras conforme necessário
//            // - Pelo menos uma letra maiúscula
//            // - Pelo menos um número
//            // - Pelo menos um caractere especial
            
//            return true;
//        }

//        private static string HashPassword(string password)
//        {
//            // TODO: Substituir por bcrypt ou similar em produção
//            // Por enquanto, SHA256 simples
//            using var sha256 = SHA256.Create();
//            var saltedPassword = $"DataEntry_Salt_{password}";
//            var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(saltedPassword));
//            return Convert.ToBase64String(hashedBytes);
//        }

//        public bool Equals(Password? other)
//        {
//            if (other is null) return false;
//            return HashedValue == other.HashedValue;
//        }

//        public override bool Equals(object? obj) => Equals(obj as Password);
//        public override int GetHashCode() => HashedValue.GetHashCode();

//        public static bool operator ==(Password left, Password right) => 
//            left?.Equals(right) ?? right is null;
//        public static bool operator !=(Password left, Password right) => !(left == right);
//    }
//} 