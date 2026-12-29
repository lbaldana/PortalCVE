using DataEntry.Client.Domain.Entities;
using DataEntry.Client.Domain.Enums;

namespace DataEntry.Client.Domain.Extensions
{
    /// <summary>
    /// Extensões para consultas de BCKKeyPersonnel no contexto Client
    /// </summary>
    public static class BCKKeyPersonnelExtensions
    {
        // Constantes para grupos de tipos
        private static readonly BCKPersonnelTypeEnum[] ExecutiveTypes = 
        [
            BCKPersonnelTypeEnum.CEO,
            BCKPersonnelTypeEnum.CFO,
            BCKPersonnelTypeEnum.CIO,
            BCKPersonnelTypeEnum.COO
        ];

        private static readonly BCKPersonnelTypeEnum[] PresidentsAndCons = 
        [
            BCKPersonnelTypeEnum.PresConsAdm,
            BCKPersonnelTypeEnum.ConsConsAdm,
            BCKPersonnelTypeEnum.PresConsFiscal,
            BCKPersonnelTypeEnum.AdmConsFiscal,
        ];

        private static readonly BCKPersonnelTypeEnum[] CommitteeTypes = 
        [
            BCKPersonnelTypeEnum.PresComAud,
            BCKPersonnelTypeEnum.ConsComAud,
        ];

        private static readonly BCKPersonnelTypeEnum[] ManagementTypes = 
        [
            BCKPersonnelTypeEnum.Partner,
            BCKPersonnelTypeEnum.Administrator
        ];

        /// <summary>
        /// Filtra por CEOs
        /// </summary>
        public static IQueryable<BCKPerson> CEOs(this IQueryable<BCKPerson> query)
            => query.ByType(BCKPersonnelTypeEnum.CEO);

        /// <summary>
        /// Filtra por CFOs
        /// </summary>
        public static IQueryable<BCKPerson> CFOs(this IQueryable<BCKPerson> query)
            => query.ByType(BCKPersonnelTypeEnum.CFO);

        /// <summary>
        /// Filtra por CIOs
        /// </summary>
        public static IQueryable<BCKPerson> CIOs(this IQueryable<BCKPerson> query)
            => query.ByType(BCKPersonnelTypeEnum.CIO);

        /// <summary>
        /// Filtra por COOs
        /// </summary>
        public static IQueryable<BCKPerson> COOs(this IQueryable<BCKPerson> query)
            => query.ByType(BCKPersonnelTypeEnum.COO);


        /// <summary>
        /// Filtra por Administradores
        /// </summary>
        public static IQueryable<BCKPerson> Administrators(this IQueryable<BCKPerson> query)
            => query.ByType(BCKPersonnelTypeEnum.Administrator);

        /// <summary>
        /// Filtra por Contadores
        /// </summary>
        public static IQueryable<BCKPerson> Accountants(this IQueryable<BCKPerson> query)
            => query.ByType(BCKPersonnelTypeEnum.Accountant);

        /// <summary>
        /// Filtra por Outros
        /// </summary>
        public static IQueryable<BCKPerson> Others(this IQueryable<BCKPerson> query)
            => query.ByType(BCKPersonnelTypeEnum.Other);

        /// <summary>
        /// Filtra por tipo específico usando enum
        /// </summary>
        public static IQueryable<BCKPerson> ByType(this IQueryable<BCKPerson> query, BCKPersonnelTypeEnum type)
            => query.Where(p => p.BCKPersonnelType != null && p.BCKPersonnelTypeId == (int)type);

        /// <summary>
        /// Filtra por BCK específico
        /// </summary>
        public static IQueryable<BCKPerson> ByBCK(this IQueryable<BCKPerson> query, int bckId)
            => query.Where(p => p.BCKId == bckId);

        /// <summary>
        /// Filtra por pessoas ativas
        /// </summary>
        public static IQueryable<BCKPerson> Active(this IQueryable<BCKPerson> query)
            => query.Where(p => p.IsActive);

        /// <summary>
        /// Filtra por executivos (C-Level)
        /// </summary>
        public static IQueryable<BCKPerson> Executives(this IQueryable<BCKPerson> query)
            => query.ByTypes(ExecutiveTypes);

        /// <summary>
        /// Filtra por conselheiros
        /// </summary>
        public static IQueryable<BCKPerson> CouncilMembers(this IQueryable<BCKPerson> query)
            => query.ByTypes(PresidentsAndCons);

        /// <summary>
        /// Filtra por sócios e administradores
        /// </summary>
        public static IQueryable<BCKPerson> PartnersAndAdministrators(this IQueryable<BCKPerson> query)
            => query.ByTypes(ManagementTypes);

        /// <summary>
        /// Filtra por múltiplos tipos
        /// </summary>
        public static IQueryable<BCKPerson> ByTypes(this IQueryable<BCKPerson> query, params BCKPersonnelTypeEnum[] types)
            => query.Where(p => p.BCKPersonnelType != null && types.Contains((BCKPersonnelTypeEnum)p.BCKPersonnelTypeId));
    }
} 