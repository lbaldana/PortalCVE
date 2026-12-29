namespace DataEntry.Shared.Common.Extensions
{
    /// <summary>
    /// String extension methods
    /// </summary>
    public static class StringExtensions
    {
        /// <summary>
        /// Remove all non-digit characters from the string
        /// </summary>
        /// <param name="value">The string value</param>
        /// <returns>A string containing only digits</returns>
        public static string OnlyDigits(this string value)
            => new string(value?.Where(char.IsDigit).ToArray() ?? []);
    }
}
