using FlightReservationSystem.Business.Dtos.ReservationDtos;
using FlightReservationSystem.Entity.Enums;
using FlightReservationSystem.Entity.Models;

namespace FlightReservationSystem.Business.Interfaces
{
    public interface IReservationService
    {
        Task<ReservationResponseDto> CancelReservationAsync(int reservationId, CancelReservationDto cancelReservationDto);
        Task<ReservationResponseDto> ConfirmReservationAsync(int reservationId);
        Task<ReservationResponseDto> CreateReservationAsync(CreateReservationDto createReservationDto);
        Task DeleteReservationAsync(int id);
        Task<ReservationResponseDto> ExpireReservationAsync(int reservationId);
        Task<int> ExpireOverdueReservationsAsync();
        Task<List<ReservationResponseDto>> GetAllReservationsAsync();
        Task<ReservationResponseDto> GetReservationByCodeAsync(string reservationCode);
        Task<ReservationResponseDto?> GetReservationByIdAsync(int id);
        Task<List<ReservationSummaryDto>> GetReservationsByDateIntervalAsync(DateTime startDate, DateTime endDate);
        Task<List<ReservationSummaryDto>> GetReservationsByFlightIdAsync(int flightId);
        Task<List<ReservationSummaryDto>> GetReservationsByPassengerIdAsync(int passengerId);
        Task<List<ReservationSummaryDto>> GetReservationsByStatusAsync(ReservationStatus status);
        Task<ReservationResponseDto> UpdateReservationAsync(int id, CreateReservationDto updateReservationDto);
    }
}