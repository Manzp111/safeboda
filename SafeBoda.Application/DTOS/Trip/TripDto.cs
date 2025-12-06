using SafeBoda.Core;
namespace SafeBoda.DTOs
{
    public class TripResponseDto
    {
        public Guid Id { get; set; }
        public Location Start { get; set; } = null!;
        public Location End { get; set; } = null!;
        public decimal Fare { get; set; }
    }

    public class GetTripResponseDto
    {
        public bool Success { get; set; }
        public string Message { get; set; } = null!;
        public TripResponseDto Data { get; set; } = null!;
    }

    public class GetTripsResponseDto
    {
        public bool Success { get; set; }
        public string Message { get; set; } = null!;
        public TripsData Data { get; set; } = null!;
    }

    public class TripsData
    {
        public int NumberOfTrips { get; set; }
        public List<TripResponseDto> Trips { get; set; } = new List<TripResponseDto>();
    }
    public class TripActionResponseDto
    {
        public bool Success { get; set; }
        public string Message { get; set; } = null!;
        public TripResponseDto? Data { get; set; } // nullable for delete
    }
}