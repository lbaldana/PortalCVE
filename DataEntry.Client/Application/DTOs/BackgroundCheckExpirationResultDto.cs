using System.Text.Json.Serialization;
using System.Xml.Serialization;

namespace DataEntry.Client.Application.DTOs
{
    public class BackgroundCheckExpirationResultDto
    {
        [JsonPropertyName("x_dgs_bck_normal_expiration_date")]
        public string NormalExpirationDate { get; set; }

        [JsonPropertyName("x_dgs_bck_additional_expiration_date")]
        public string AdditionalExpirationDate { get; set; }

        [JsonPropertyName("x_dgs_bck_sanction_expiration_date")]
        public string SanctionExpirationDate { get; set; }
    }
}
