using System;

namespace DataEntry.Shared.Common.Extensions
{
    /// <summary>
    /// Extensões para DateTime para lidar com fuso horário do Brasil
    /// </summary>
    public static class DateTimeExtensions
    {
        /// <summary>
        /// Obtém o horário atual no fuso horário do Brasil (UTC-3)
        /// </summary>
        /// <returns>DateTime no fuso horário do Brasil</returns>
        public static DateTime GetBrazilianTime()
        {
            return TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, GetBrazilianTimeZone());
        }

        /// <summary>
        /// Obtém o fuso horário do Brasil
        /// </summary>
        /// <returns>TimeZoneInfo do Brasil</returns>
        public static TimeZoneInfo GetBrazilianTimeZone()
        {
            try
            {
                // Tenta obter o fuso horário do Brasil
                return TimeZoneInfo.FindSystemTimeZoneById("E. South America Standard Time");
            }
            catch
            {
                // Fallback para UTC-3 se não conseguir encontrar o fuso horário específico
                return TimeZoneInfo.CreateCustomTimeZone("Brazilian Time", TimeSpan.FromHours(-3), "Brazilian Time", "Brazilian Time");
            }
        }

        /// <summary>
        /// Converte um DateTime UTC para o fuso horário do Brasil
        /// </summary>
        /// <param name="utcDateTime">DateTime em UTC</param>
        /// <returns>DateTime no fuso horário do Brasil</returns>
        public static DateTime ToBrazilianTime(this DateTime utcDateTime)
        {
            if (utcDateTime.Kind != DateTimeKind.Utc)
            {
                throw new ArgumentException("O DateTime deve estar em UTC", nameof(utcDateTime));
            }

            return TimeZoneInfo.ConvertTimeFromUtc(utcDateTime, GetBrazilianTimeZone());
        }

        /// <summary>
        /// Converte um DateTime do fuso horário do Brasil para UTC
        /// </summary>
        /// <param name="brazilianDateTime">DateTime no fuso horário do Brasil</param>
        /// <returns>DateTime em UTC</returns>
        public static DateTime ToUtc(this DateTime brazilianDateTime)
        {
            return TimeZoneInfo.ConvertTimeToUtc(brazilianDateTime, GetBrazilianTimeZone());
        }
    }
} 