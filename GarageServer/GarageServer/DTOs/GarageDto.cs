using System.ComponentModel.DataAnnotations;

namespace GarageServer.DTOs
{
    public class GarageDto
    {
        [Range(1, int.MaxValue, ErrorMessage = "License number must be greater than 0")]
        public int MisparMosach { get; set; }

        [Required(ErrorMessage = "Name is required")]
        [StringLength(100, ErrorMessage = "Name cannot exceed 100 characters")]
        public string ShemMosach { get; set; } = string.Empty;

        [Required(ErrorMessage = "City (Yishuv) is required")]
        public string ShemYishuv { get; set; } = string.Empty;

        public string Ktovet { get; set; } = string.Empty;
        public string Mikud { get; set; } = string.Empty;
        public string Telefon { get; set; } = string.Empty;
        public string SugMosach { get; set; } = string.Empty;

        [Required(ErrorMessage = "Profession is required")]
        public string Miktzoa { get; set; } = string.Empty;

        public string MenahelMiktzoa { get; set; } = string.Empty;
        public int RashamHavarot { get; set; }
    }
}