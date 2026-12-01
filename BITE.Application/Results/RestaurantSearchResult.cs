using BITE.Core.Entities;

namespace BITE.Application.Results;

public record RestaurantSearchResult(Restaurant Restaurant, decimal DistanceInKm, bool IsOpen);
