using System;
using System.Net;
using System.Net.Http.Json;
using System.Threading.Tasks;
using SafeBoda.Api;
using SafeBoda.Core;
using SafeBoda.DTOs;
#nullable disable
using Xunit;

public class TripControllerIntegrationTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;

    public TripControllerIntegrationTests(CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GetTrips_ReturnsTrips()
    {
        var response = await _client.GetAsync("/trip/list");
        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadFromJsonAsync<GetTripsResponseDto>();
        Assert.True(result.Success);
        Assert.NotEmpty(result.Data.Trips);
    }

    [Fact]
    public async Task GetTrip_ReturnsTrip_WhenExists()
    {
        var listResponse = await _client.GetAsync("/trip/list");
        var listResult = await listResponse.Content.ReadFromJsonAsync<GetTripsResponseDto>();
        var tripId = listResult.Data.Trips[0].Id;

        var response = await _client.GetAsync($"/trip/detail/{tripId}");
        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadFromJsonAsync<GetTripResponseDto>();
        Assert.True(result.Success);
        Assert.Equal(tripId, result.Data.Id);
    }

    [Fact]
    public async Task CreateTrip_CreatesNewTrip()
    {
        var newTrip = new Trip
        {
            Id = Guid.NewGuid(),
            RiderId = Guid.NewGuid(),
            DriverId = Guid.NewGuid(),
            Start = new Location(),
            End = new Location(),
            Fare = 7000,
            RequestTime = DateTime.UtcNow
        };

        var response = await _client.PostAsJsonAsync("/trip", newTrip);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var result = await response.Content.ReadFromJsonAsync<TripActionResponseDto>();
        Assert.True(result.Success);
        Assert.Equal(newTrip.Id, result.Data.Id);
    }

    [Fact]
    public async Task UpdateTrip_UpdatesExistingTrip()
    {
        var listResponse = await _client.GetAsync("/trip/list");
        var listResult = await listResponse.Content.ReadFromJsonAsync<GetTripsResponseDto>();
        var trip = listResult.Data.Trips[0];

        var updatedTrip = new Trip
        {
            Start = new Location(),
            End = new Location(),
            Fare = 9000,
            RiderId = Guid.NewGuid(),
            DriverId = Guid.NewGuid(),
            RequestTime = DateTime.UtcNow
        };

        var response = await _client.PutAsJsonAsync($"/trip/update/{trip.Id}", updatedTrip);
        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadFromJsonAsync<TripActionResponseDto>();
        Assert.True(result.Success);
        Assert.Equal(9000, result.Data.Fare);
    }

    [Fact]
    public async Task PatchTrip_PartiallyUpdatesTrip()
    {
        var listResponse = await _client.GetAsync("/trip/list");
        var listResult = await listResponse.Content.ReadFromJsonAsync<GetTripsResponseDto>();
        var trip = listResult.Data.Trips[0];

        var patchTrip = new Trip { Fare = 12000 };
        var response = await _client.PatchAsJsonAsync($"/trip/partialUpdate/{trip.Id}", patchTrip);
        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadFromJsonAsync<TripActionResponseDto>();
        Assert.True(result.Success);
        Assert.Equal(12000, result.Data.Fare);
    }

    [Fact]
    public async Task DeleteTrip_DeletesTrip()
    {
        var newTrip = new Trip
        {
            Id = Guid.NewGuid(),
            RiderId = Guid.NewGuid(),
            DriverId = Guid.NewGuid(),
            Start = new Location(),
            End = new Location(),
            Fare = 5000,
            RequestTime = DateTime.UtcNow
        };
        await _client.PostAsJsonAsync("/trip", newTrip);

        var response = await _client.DeleteAsync($"/trip/delete/{newTrip.Id}");
        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadFromJsonAsync<TripActionResponseDto>();
        Assert.True(result.Success);

        var getResponse = await _client.GetAsync($"/trip/detail{newTrip.Id}");
        Assert.Equal(HttpStatusCode.NotFound, getResponse.StatusCode);
    }
}
