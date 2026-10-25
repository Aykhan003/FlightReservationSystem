namespace FlightReservationSystem.Business.Interfaces
{
    public interface IAircraftService
    {
        Task<bool> AircraftExistsAsync(int id);

        Task<AircraftResponseDto> CreateAircraftAsync(
            CreateAircraftDto dto);

        Task DeleteAircraftAsync(int id);

        Task<AircraftResponseDto> GetAircraftByIdAsync(int id);

        Task<int> GetAircraftCountAsync(
            AircraftStatus? status = null);

        Task<List<FlightResponseDto>> GetAircraftFlights(
            int aircraftId);

        Task<List<AircraftResponseDto>> GetAircraftsByStatusAsync(
            AircraftStatus status);

        Task<List<AircraftResponseDto>> GetAllAircraftsAsync();

        Task<AircraftResponseDto> UpdateAircraftAsync(
            int id,
            UpdateAircraftDto dto);
    }
}
