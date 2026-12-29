using System.Xml.Serialization;

namespace DataEntry.Client.Application.DTOs
{
    public class BackgroundCheckExpirationResponseDto
    {
        public List<BackgroundCheckExpirationResultDto> Result { get; set; }

    }
}
