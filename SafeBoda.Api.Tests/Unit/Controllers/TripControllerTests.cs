#nullable disable
using Xunit;
using Moq;
using SafeBoda.Api.Controllers;
using SafeBoda.Core;
using SafeBoda.DTOs;
using Microsoft.AspNetCore.Mvc;
using SafeBoda.Infrastructure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SafeBoda.Api.Tests.Controllers
{
    public class TripControllerTests
    {
        private readonly Mock<ITripRepositoryDb> _mockRepo;
        private readonly TripController _controller;

        public TripControllerTests()
        {
            _mockRepo = new Mock<ITripRepositoryDb>();
            _controller = new TripController(_mockRepo.Object);
        }

        // GET /trip/list test
        [Fact]
        public async Task GetTripsListTest()
        {
            var trips = new List<Trip>
            {
                new Trip { Id = Guid.NewGuid(), Start = new Location(), End = new Location(), Fare = 5000 }
            };
            _mockRepo.Setup(r => r.GetActiveTripsAsync()).ReturnsAsync(trips);

            var result = await _controller.GetTrips() as OkObjectResult;

            Assert.NotNull(result);
            Assert.Equal(200, result.StatusCode);

            var response = result.Value as GetTripsResponseDto;
            Assert.NotNull(response);
            Assert.True(response.Success);
            Assert.Equal("Trips retrieved successfully", response.Message);
            Assert.Equal(1, response.Data.NumberOfTrips);
            Assert.Single(response.Data.Trips);
            Assert.Equal(trips[0].Id, response.Data.Trips[0].Id);
        }

        // GET /trip/detail{id}
        [Fact]
        public async Task GetTrip_ReturnsNotFound_WhenTripNotExist()
        {
            _mockRepo.Setup(r => r.GetTripByIdAsync(It.IsAny<Guid>())).ReturnsAsync((Trip)null);

            var result = await _controller.GetTrip(Guid.NewGuid());

            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task GetTripWithIdTest()
        {
            var trip = new Trip { Id = Guid.NewGuid(), Fare = 3000, Start = new Location(), End = new Location() };
            _mockRepo.Setup(r => r.GetTripByIdAsync(trip.Id)).ReturnsAsync(trip);

            var result = await _controller.GetTrip(trip.Id) as OkObjectResult;

            Assert.NotNull(result);
            Assert.Equal(200, result.StatusCode);

            var response = result.Value as GetTripResponseDto;
            Assert.NotNull(response);
            Assert.True(response.Success);
            Assert.Equal("Trip retrieved successfully", response.Message);
            Assert.Equal(trip.Id, response.Data.Id);
            Assert.Equal(trip.Fare, response.Data.Fare);
        }

        // POST /trip
        [Fact]
        public async Task CreateTrip_ReturnsConflict_WhenTripExistsTest()
        {
            var trip = new Trip { Id = Guid.NewGuid() };
            _mockRepo.Setup(r => r.GetTripByIdAsync(trip.Id)).ReturnsAsync(trip);

            var result = await _controller.CreateTrip(trip) as ObjectResult;

            Assert.NotNull(result);
            Assert.Equal(409, result.StatusCode);

            var response = result.Value as TripActionResponseDto;
            Assert.NotNull(response);
            Assert.False(response.Success);
            Assert.Equal("Trip with the same ID already exists.", response.Message);
            Assert.Null(response.Data);
        }

        [Fact]
        public async Task CreateTripTest()
        {
            var trip = new Trip { Id = Guid.NewGuid(), Start = new Location(), End = new Location(), Fare = 4000 };
            _mockRepo.Setup(r => r.GetTripByIdAsync(trip.Id)).ReturnsAsync((Trip)null);

            var result = await _controller.CreateTrip(trip) as CreatedAtActionResult;

            Assert.NotNull(result);
            Assert.Equal(201, result.StatusCode);

            var response = result.Value as TripActionResponseDto;
            Assert.NotNull(response);
            Assert.True(response.Success);
            Assert.Equal("Trip created successfully", response.Message);
            Assert.Equal(trip.Id, response.Data.Id);

            _mockRepo.Verify(r => r.AddTripAsync(trip), Times.Once);
        }

        // PUT /trip/update{id}
        [Fact]
        public async Task UpdateTripOfWrongOd()
        {
            _mockRepo.Setup(r => r.UpdateTripAsync(It.IsAny<Guid>(), It.IsAny<Trip>()))
                     .ReturnsAsync((Trip)null);

            var result = await _controller.UpdateTrip(Guid.NewGuid(), new Trip());

            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task UpdateTripTest()
        {
            var trip = new Trip { Id = Guid.NewGuid(), Start = new Location(), End = new Location(), Fare = 2000 };
            _mockRepo.Setup(r => r.UpdateTripAsync(trip.Id, trip)).ReturnsAsync(trip);

            var result = await _controller.UpdateTrip(trip.Id, trip) as OkObjectResult;

            Assert.NotNull(result);
            Assert.Equal(200, result.StatusCode);

            var response = result.Value as TripActionResponseDto;
            Assert.NotNull(response);
            Assert.True(response.Success);
            Assert.Equal("Trip updated successfully", response.Message);
            Assert.Equal(trip.Id, response.Data.Id);
        }

        // PATCH /trip/partialUpdate{id}
        [Fact]
        public async Task PatchTripOF_WrongId()
        {
            _mockRepo.Setup(r => r.PatchTripAsync(It.IsAny<Guid>(), It.IsAny<Trip>()))
                     .ReturnsAsync((Trip)null);

            var result = await _controller.PatchTrip(Guid.NewGuid(), new Trip());

            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task PatchTripTest()
        {
            var trip = new Trip { Id = Guid.NewGuid(), Start = new Location(), End = new Location(), Fare = 2500 };
            _mockRepo.Setup(r => r.PatchTripAsync(trip.Id, trip)).ReturnsAsync(trip);

            var result = await _controller.PatchTrip(trip.Id, trip) as OkObjectResult;

            Assert.NotNull(result);
            Assert.Equal(200, result.StatusCode);

            var response = result.Value as TripActionResponseDto;
            Assert.NotNull(response);
            Assert.True(response.Success);
            Assert.Equal("Trip partially updated successfully", response.Message);
            Assert.Equal(trip.Id, response.Data.Id);
        }

        // DELETE /trip/delete{id}
        [Fact]
        public async Task DeleteTripOfWrongId()
        {
            _mockRepo.Setup(r => r.DeleteTripAsync(It.IsAny<Guid>())).ReturnsAsync((Trip)null);

            var result = await _controller.DeleteTrip(Guid.NewGuid());

            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task DeleteTripTest()
        {
            var trip = new Trip { Id = Guid.NewGuid() };
            _mockRepo.Setup(r => r.DeleteTripAsync(trip.Id)).ReturnsAsync(trip);

            var result = await _controller.DeleteTrip(trip.Id) as OkObjectResult;

            Assert.NotNull(result);
            Assert.Equal(200, result.StatusCode);

            var response = result.Value as TripActionResponseDto;
            Assert.NotNull(response);
            Assert.True(response.Success);
            Assert.Equal("Trip deleted successfully", response.Message);
            Assert.Null(response.Data);
        }
    }
}
