using System.Net.Http.Json;

namespace SafeBoda.Services
{
    public interface ITripsService
    {
        Task<TripListResponse> GetTripsAsync();
        Task AddTripAsync(TripDto trip);
        Task UpdateTripAsync(TripDto trip);
        Task DeleteTripAsync(string id);
    }

    public class TripsService : ITripsService
    {
        private readonly HttpClient _http;

        public TripsService(HttpClient http)
        {
            _http = http;
        }

        public async Task<TripListResponse> GetTripsAsync()
        {
            return await _http.GetFromJsonAsync<TripListResponse>("trip/list");
        }

        public async Task AddTripAsync(TripDto trip)
        {
            await _http.PostAsJsonAsync("trip/add", trip);
        }

        public async Task UpdateTripAsync(TripDto trip)
        {
            await _http.PutAsJsonAsync($"trip/edit/{trip.id}", trip);
        }

        public async Task DeleteTripAsync(string id)
        {
            await _http.DeleteAsync($"trip/delete/{id}");
        }
    }

    // ------------------------------
    // DATA MODELS
    // ------------------------------

    public class TripListResponse
    {
        public bool success { get; set; }
        public string message { get; set; }
        public TripData data { get; set; }
    }

    public class TripData
    {
        public int number_of_trips { get; set; }
        public List<TripDto> trip { get; set; }
    }

    public class TripDto
    {
        public string id { get; set; }
        public Point start { get; set; } = new Point();
        public Point end { get; set; } = new Point();
        public decimal fare { get; set; }
        public DateTime requestTime { get; set; }
        public string riderId { get; set; }
        public string driverId { get; set; }
    }

    public class Point
    {
        public string id { get; set; }
        public double latitude { get; set; }
        public double longitude { get; set; }
    }
}