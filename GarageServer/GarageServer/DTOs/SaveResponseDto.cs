namespace GarageServer.DTOs
{
    public class SaveResponseDto
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public int AddedCount { get; set; }
    }
}