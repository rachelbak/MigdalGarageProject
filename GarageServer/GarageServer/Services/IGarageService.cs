using GarageServer.DTOs;
using GarageServer.Models;

namespace GarageServer.Services
{
    public interface IGarageService
    {
        Task<List<Garage>> GetAllGaragesAsync();
        Task<List<GarageDto>> GetGovDataAsync();
        Task<SaveResponseDto> AddGaragesAsync(List<GarageDto> garagesDtos);
    }
}