using DataEntry.Client.Domain.Entities;
using System.Collections.Generic;

namespace DataEntry.Client.Application.DTOs
{
    /// <summary>
    /// DTO consolidado que contém todos os dados dos steps de um cliente
    /// Usado para Central de Cadastro editar clientes parcialmente criados
    /// </summary>
    public class AllStepsDataDto
    {
        /// <summary>
        /// Dados básicos do cliente
        /// </summary>
        public ClientBasicDataDto BasicData { get; set; } = null!;
        
        /// <summary>
        /// Dados de endereço
        /// </summary>
        public AddressStepDataDto? AddressData { get; set; }
        
        /// <summary>
        /// Dados de contatos
        /// </summary>
        public List<ContactsStepDataDto>? ContactsData { get; set; }
        
        /// <summary>
        /// Dados de background check
        /// </summary>
        public BackgroundCheckStepDataDto? BackgroundCheckData { get; set; }
        
        /// <summary>
        /// Dados de executivos
        /// </summary>
        public List<ExecutivesStepDataDto>? ExecutivesData { get; set; }
        
        /// <summary>
        /// Dados de responsáveis pela conta
        /// </summary>
        public List<ClientResponsiblePersonnelWithUserDto>? ResponsiblePersonnelData { get; set; }
        
        /// <summary>
        /// ID do cliente
        /// </summary>
        public int ClientId { get; set; }
        
        /// <summary>
        /// Indica se o cliente foi parcialmente criado
        /// </summary>
        public bool IsPartiallyCreated { get; set; }
        
        /// <summary>
        /// Lista de steps já completados
        /// </summary>
        public List<string> CompletedSteps { get; set; } = new List<string>();
        
        /// <summary>
        /// Status atual do cliente
        /// </summary>
        public string CurrentStatus { get; set; } = string.Empty;

        public List<ClientManagement>? ClientManagementData { get; set; }
    }
}
