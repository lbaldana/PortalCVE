using DataEntry.Identity.Domain.Entities;
using System.Text.Json.Serialization;

namespace DataEntry.Application.DTOs
{
    public class SystemProfilePermissionDto
    {
        public int Id { get; set; }

        public int SystemProfileId { get; set; }

        public int PermissionId { get; set; }

        public virtual SystemProfileDto? SystemProfile { get; set; }

        public virtual PermissionDto? Permission { get; set; }




    }
}


