using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using SafeBoda.Core;
using SafeBoda.Infrastructure;
using SafeBoda.DTOs;
using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;

namespace SafeBoda.Api.Controllers
{
    // [Authorize]
    [ApiController]
    [Route("trip")]
    public class TripController : ControllerBase
    {
        private readonly ITripRepositoryDb _tripRepo;
        private readonly IMemoryCache _cache;

        public TripController(ITripRepositoryDb tripRepo, IMemoryCache cache)
        {
            _tripRepo = tripRepo;
            _cache = cache;
        }

        [HttpGet("list")]
        public async Task<IActionResult> GetTrips()
        {
            const string cacheKey = "trips_all";

            if (!_cache.TryGetValue(cacheKey, out GetTripsResponseDto response))
            {
                var trips = await _tripRepo.GetActiveTripsAsync();

                response = new GetTripsResponseDto
                {
                    Success = true,
                    Message = "Trips retrieved successfully",
                    Data = new TripsData
                    {
                        NumberOfTrips = trips.Count,
                        Trips = trips.Select(t => new TripResponseDto
                        {
                            Id = t.Id,
                            Start = t.Start,
                            End = t.End,
                            Fare = t.Fare
                        }).ToList()
                    }
                };

                // Cache for 30 seconds (adjust as needed)
                _cache.Set(cacheKey, response, new MemoryCacheEntryOptions
                {
                    AbsoluteExpirationRelativeToNow = TimeSpan.FromSeconds(30)
                });
            }

            return Ok(response);
        }

        [HttpGet("detail/{id}")]
        public async Task<IActionResult> GetTrip(Guid id)
        {
            var cacheKey = $"trip_{id}";

            if (!_cache.TryGetValue(cacheKey, out GetTripResponseDto response))
            {
                var trip = await _tripRepo.GetTripByIdAsync(id);
                if (trip == null) return NotFound();

                response = new GetTripResponseDto
                {
                    Success = true,
                    Message = "Trip retrieved successfully",
                    Data = new TripResponseDto
                    {
                        Id = trip.Id,
                        Start = trip.Start,
                        End = trip.End,
                        Fare = trip.Fare
                    }
                };

                _cache.Set(cacheKey, response, new MemoryCacheEntryOptions
                {
                    AbsoluteExpirationRelativeToNow = TimeSpan.FromSeconds(30)
                });
            }

            return Ok(response);
        }

        [HttpPost]
        public async Task<IActionResult> CreateTrip([FromBody] Trip trip)
        {
            var tripExists = await _tripRepo.GetTripByIdAsync(trip.Id);
            if (tripExists != null)
            {
                return Conflict(new TripActionResponseDto
                {
                    Success = false,
                    Message = "Trip with the same ID already exists.",
                    Data = null
                });
            }

            await _tripRepo.AddTripAsync(trip);

            // invalidate caches
            _cache.Remove("trips_all");
            _cache.Remove($"trip_{trip.Id}");

            return CreatedAtAction(nameof(GetTrip), new { id = trip.Id }, new TripActionResponseDto
            {
                Success = true,
                Message = "Trip created successfully",
                Data = new TripResponseDto
                {
                    Id = trip.Id,
                    Start = trip.Start,
                    End = trip.End,
                    Fare = trip.Fare
                }
            });
        }

        [HttpPut("update/{id}")]
        public async Task<IActionResult> UpdateTrip(Guid id, [FromBody] Trip trip)
        {
            var updated = await _tripRepo.UpdateTripAsync(id, trip);
            if (updated == null) return NotFound();

            // invalidate cache for updated trip and list
            _cache.Remove($"trip_{id}");
            _cache.Remove("trips_all");

            var response = new TripActionResponseDto
            {
                Success = true,
                Message = "Trip updated successfully",
                Data = new TripResponseDto
                {
                    Id = updated.Id,
                    Start = updated.Start,
                    End = updated.End,
                    Fare = updated.Fare
                }
            };

            return Ok(response);
        }

        [NonAction]
        public async Task<IActionResult> PatchTrip(Guid id, [FromBody] Trip trip)
        {
            if (trip == null) return BadRequest("Invalid payload");

            var patched = await _tripRepo.PatchTripAsync(id, trip);
            if (patched == null) return NotFound();

            // invalidate cache
            _cache.Remove($"trip_{id}");
            _cache.Remove("trips_all");

            var response = new TripActionResponseDto
            {
                Success = true,
                Message = "Trip partially updated successfully",
                Data = new TripResponseDto
                {
                    Id = patched.Id,
                    Start = patched.Start,
                    End = patched.End,
                    Fare = patched.Fare
                }
            };

            return Ok(response);
        }

        [HttpPatch("partialUpdate/{id}")]
        public async Task<IActionResult> PatchTripFromJson(Guid id, [FromBody] System.Text.Json.JsonElement body)
        {
            var trip = System.Text.Json.JsonSerializer.Deserialize<Trip>(body.GetRawText(), new System.Text.Json.JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });
            if (trip == null) return BadRequest("Invalid payload");

            return await PatchTrip(id, trip);
        }

        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> DeleteTrip(Guid id)
        {
            var deleted = await _tripRepo.DeleteTripAsync(id);
            if (deleted == null) return NotFound();

            var response = new TripActionResponseDto
            {
                Success = true,
                Message = "Trip deleted successfully",
                Data = null
            };

            return Ok(response);
        }
    }
}
