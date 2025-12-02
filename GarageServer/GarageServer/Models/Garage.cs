using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GarageServer.Models
{
    public class Garage
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        public int MisparMosach { get; set; }
        public string ShemMosach { get; set; } = string.Empty;
        public string ShemYishuv { get; set; } = string.Empty;
        public string Ktovet { get; set; } = string.Empty;
        public string Mikud { get; set; } = string.Empty;
        public string Telefon { get; set; } = string.Empty;
        public string SugMosach { get; set; } = string.Empty;
        public string Miktzoa { get; set; } = string.Empty;
        public string MenahelMiktzoa { get; set; } = string.Empty;
        public int RashamHavarot { get; set; }
    }
}