using BITE.Core.Entities;

namespace BITE.Application.Services;

public static class DistanceCalculator
{
    public static decimal CalculateDistanceInKm(
        Coordinates start,
        Coordinates destination)
    {
        const double earthRadiusInKm = 6371;

        double lat1 = ToRadians((double)start.Latitude);
        double lon1 = ToRadians((double)start.Longitude);
        double lat2 = ToRadians((double)destination.Latitude);
        double lon2 = ToRadians((double)destination.Longitude);

        double deltaLat = lat2 - lat1;
        double deltaLon = lon2 - lon1;

        double a =
            Math.Pow(Math.Sin(deltaLat / 2), 2) +
            Math.Cos(lat1) *
            Math.Cos(lat2) *
            Math.Pow(Math.Sin(deltaLon / 2), 2);

        double c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));

        double distance = earthRadiusInKm * c;

        return (decimal)distance;
    }

    private static double ToRadians(double degrees)
    {
        return degrees * Math.PI / 180;
    }
}