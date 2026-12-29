using System.Text.RegularExpressions;

namespace DataEntry.Identity.Domain.ValueObjects
{
    public class Email : IEquatable<Email>
    {
        private static readonly Regex EmailRegex = new(
            @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$",
            RegexOptions.Compiled | RegexOptions.IgnoreCase);

        public string Value { get; private set; }

        public Email(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Email não pode ser vazio", nameof(value));

            if (!EmailRegex.IsMatch(value))
                throw new ArgumentException("Formato de email inválido", nameof(value));

            Value = value.ToLowerInvariant().Trim();
        }

        public static implicit operator string(Email email) => email.Value;
        public static implicit operator Email(string value) => new(value);

        public bool Equals(Email? other)
        {
            if (other is null) return false;
            return Value == other.Value;
        }

        public override bool Equals(object? obj) => Equals(obj as Email);
        public override int GetHashCode() => Value.GetHashCode();
        public override string ToString() => Value;

        public static bool operator ==(Email left, Email right) => 
            left?.Equals(right) ?? right is null;
        public static bool operator !=(Email left, Email right) => !(left == right);
    }
} 