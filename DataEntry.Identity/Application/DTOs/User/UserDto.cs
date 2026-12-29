using DataEntry.Identity.Domain.Entities;
using System.ComponentModel.DataAnnotations;

namespace DataEntry.Application.DTOs
{
    public class UserDto
    {

        #region Chave Prim�ria


        public int UserID { get; set; }

        #endregion

        #region Identificadores Externos

        public string? UserSmartnetId { get; set; }


        public string? UserJupiterId { get; set; }

        public string? UserGuid { get; set; }


        public string? GlobalEmployeeCode { get; set; }

        #endregion

        #region Informa��es Pessoais


        public string Email { get; set; } = string.Empty;


        public string Name { get; set; } = string.Empty;

        #endregion

        #region Relacionamento com �rea e Fun��o


        public int? AreaID { get; set; }


        public string? Function { get; set; }

        #endregion

        #region Status e Auditoria


        public DateTime CreatedAt { get; set; }


        public DateTime? LastLoginAt { get; set; }


        public bool IsActive { get; set; } = true;

        #endregion

        #region Propriedades de Navega��o

        public virtual AreaDto? Area { get; set; }

        #endregion
    }



}


