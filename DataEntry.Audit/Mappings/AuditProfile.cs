using AutoMapper;
using DataEntry.Audit.Application.DTOs;
using DataEntry.Audit.Domain.Entities;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace DataEntry.Audit.Mappings
{
    /// <summary>
    /// Perfil de mapeamento para entidades de auditoria
    /// </summary>
    public class AuditProfile : Profile
    {
        public AuditProfile()
        {
            // Mapeamento para o DTO com informações de integração
            CreateMap<AuditEntry, AuditEntryWithIntegrationDto>()
                .ForMember(dest => dest.CompanyName, opt => opt.MapFrom(src => 
                    ExtractCompanyNameFromJson(src.NewValues)))
                .ForMember(dest => dest.TaxID, opt => opt.MapFrom(src => 
                    ExtractTaxIDFromJson(src.NewValues)))
                .ForMember(dest => dest.TicketNumber, opt => opt.MapFrom(src => 
                    ExtractTicketNumber(src.AdditionalInfo)))
                .ForMember(dest => dest.IntegrationControl, opt => opt.Ignore()); // Este será definido manualmente no service
        }

        /// <summary>
        /// Extrai o nome da empresa do JSON
        /// </summary>
        private static string? ExtractCompanyNameFromJson(string? newValues)
        {
            if (string.IsNullOrEmpty(newValues))
                return null;

            try
            {
                var jsonData = JsonSerializer.Deserialize<Dictionary<string, object>>(newValues);
                if (jsonData != null)
                {
                    return jsonData.GetValueOrDefault("OrgName")?.ToString() ?? 
                           jsonData.GetValueOrDefault("EntityName")?.ToString() ?? 
                           jsonData.GetValueOrDefault("CompanyName")?.ToString();
                }
            }
            catch
            {
                // Ignora erros de parsing JSON
            }

            return null;
        }

        /// <summary>
        /// Extrai o TaxID do JSON
        /// </summary>
        private static string? ExtractTaxIDFromJson(string? newValues)
        {
            if (string.IsNullOrEmpty(newValues))
                return null;

            try
            {
                var jsonData = JsonSerializer.Deserialize<Dictionary<string, object>>(newValues);
                if (jsonData != null)
                {
                    return jsonData.GetValueOrDefault("TaxID")?.ToString();
                }
            }
            catch
            {
                // Ignora erros de parsing JSON
            }

            return null;
        }

        /// <summary>
        /// Extrai o número do ticket do AdditionalInfo
        /// </summary>
        private static string? ExtractTicketNumber(string? additionalInfo)
        {
            if (string.IsNullOrEmpty(additionalInfo))
                return null;

            var ticketMatch = Regex.Match(additionalInfo, @"Integration Control #(\d+)");
            return ticketMatch.Success ? ticketMatch.Groups[1].Value : null;
        }
    }
} 