using System.Text.Json.Serialization;

namespace GarageServer.DTOs
{
    public class GovApiResponse
    {
        [JsonPropertyName("result")]
        public GovResult Result { get; set; }
    }

    public class GovResult
    {
        [JsonPropertyName("records")]
        public List<GarageGovDto> Records { get; set; }
    }

    public class GarageGovDto
    {
        [JsonPropertyName("mispar_mosah")]
        public int? MisparMosach { get; set; }

        [JsonPropertyName("shem_mosah")]
        public string ShemMosach { get; set; } = string.Empty;

        [JsonPropertyName("yishuv")]
        public string ShemYishuv { get; set; } = string.Empty;

        [JsonPropertyName("ktovet")]
        public string Ktovet { get; set; } = string.Empty;
       
        [JsonPropertyName("mikud")]
        public object? Mikud { get; set; } // Object because API returns mixed types sometimes

        [JsonPropertyName("telephone")]
        public string Telefon { get; set; } = string.Empty;

        [JsonPropertyName("sug_mosah")]
        public string SugMosach { get; set; } = string.Empty;

        [JsonPropertyName("miktzoa")]
        public string Miktzoa { get; set; } = string.Empty;

        [JsonPropertyName("menahel_miktzoa")]
        public string MenahelMiktzoa { get; set; } = string.Empty;

        [JsonPropertyName("rasham_havarot")]
        public int? RashamHavarot { get; set; }
    }
}