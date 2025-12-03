using GarageServer.Data;
using GarageServer.DTOs;
using GarageServer.Models;
using Microsoft.EntityFrameworkCore;

namespace GarageServer.Services
{
    public class GarageService : IGarageService
    {
        private readonly AppDbContext _context;
        private readonly HttpClient _httpClient;
        private readonly ILogger<GarageService> _logger;

        // Requirements specify limit=5
        private const string GOV_API_URL = "https://data.gov.il/api/3/action/datastore_search?resource_id=bb68386a-a331-4bbc-b668-bba2766d517d&limit=5";

        public GarageService(AppDbContext context, HttpClient httpClient, ILogger<GarageService> logger)
        {
            _context = context;
            _httpClient = httpClient;
            _logger = logger;
        }

        /// <summary>
        /// Retrieves all garages currently saved in the database.
        /// </summary>
        public async Task<List<Garage>> GetAllGaragesAsync()
        {
            return await _context.Garages
                .OrderByDescending(g => g.Id) // Show newest first
                .ToListAsync();
        }

        /// <summary>
        /// Fetches data from the external Government API.
        /// </summary>
        public async Task<List<GarageDto>> GetGovDataAsync()
        {
            try
            {
                var response = await _httpClient.GetFromJsonAsync<GovApiResponse>(GOV_API_URL);

                if (response?.Result?.Records == null)
                    return new List<GarageDto>();

                return response.Result.Records.Select(MapGovToDto).ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching data from Government API");
                return new List<GarageDto>();
            }
        }

        /// <summary>
        /// Adds new garages to the database. Filters out garages that already exist based on License Number.
        /// </summary>
        public async Task<SaveResponseDto> AddGaragesAsync(List<GarageDto> garagesDtos)
        {
            var response = new SaveResponseDto { Success = true };

            if (garagesDtos == null || !garagesDtos.Any()) 
            {
                response.Message = "No data received.";
                return response;
            }

            // 1. Identify IDs of incoming garages
            var incomingIds = garagesDtos.Select(g => g.MisparMosach).Distinct().ToList();

            // 2. Fetch IDs that already exist in DB to prevent duplicates (Double check server-side)
            var existingIds = await _context.Garages
                .Where(g => incomingIds.Contains(g.MisparMosach))
                .Select(g => g.MisparMosach)
                .ToListAsync();

            // 3. Filter out existing ones
            var newGarages = garagesDtos
                .Where(g => !existingIds.Contains(g.MisparMosach))
                .GroupBy(g => g.MisparMosach) // Remove duplicates within the request itself
                .Select(g => g.First())
                .Select(MapDtoToEntity)
                .ToList();

            if (newGarages.Any())
            {
                await _context.Garages.AddRangeAsync(newGarages);
                await _context.SaveChangesAsync();
                
                response.AddedCount = newGarages.Count;
                response.Message = $"Successfully added {newGarages.Count} new garages.";
            }
            else
            {
                response.Message = "No new garages were added (all selected garages already exist).";
            }

            return response;
        }

        // --- Mappers ---

        private GarageDto MapGovToDto(GarageGovDto g) => new GarageDto
        {
            MisparMosach = g.MisparMosach ?? 0,
            ShemMosach = g.ShemMosach ?? "Unknown",
            ShemYishuv = g.ShemYishuv ?? "",
            Ktovet = g.Ktovet ?? "",
            Mikud = g.Mikud?.ToString() ?? "",
            Telefon = g.Telefon ?? "",
            SugMosach = g.SugMosach ?? "",
            Miktzoa = g.Miktzoa ?? "",
            MenahelMiktzoa = g.MenahelMiktzoa ?? "",
            RashamHavarot = g.RashamHavarot ?? 0
        };

        private Garage MapDtoToEntity(GarageDto dto) => new Garage
        {
            MisparMosach = dto.MisparMosach,
            ShemMosach = dto.ShemMosach,
            ShemYishuv = dto.ShemYishuv,
            Ktovet = dto.Ktovet,
            Mikud = dto.Mikud,
            Telefon = dto.Telefon,
            SugMosach = dto.SugMosach,
            Miktzoa = dto.Miktzoa,
            MenahelMiktzoa = dto.MenahelMiktzoa,
            RashamHavarot = dto.RashamHavarot
        };
    }
}