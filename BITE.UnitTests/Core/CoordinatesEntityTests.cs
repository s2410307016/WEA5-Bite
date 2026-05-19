using BITE.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace BITE.Tests.Core
{
    public class CoordinatesEntityTests
    {
        [Fact]
        public void Constructor_WithValidCoordinates_CreatesObject()
        {
            var coordinates = new Coordinates(48.30m, 14.29m);

            Assert.Equal(48.30m, coordinates.Latitude);
            Assert.Equal(14.29m, coordinates.Longitude);
        }

        [Fact]
        public void Coordinates_WithInvalidLatitude_ThrowsException()
        {
            Assert.Throws<ArgumentOutOfRangeException>(
                () => new Coordinates(100m, 10m)
            );
        }

        [Fact]
        public void Constructor_WithLatitudeBelowMinus90_ThrowsException()
        {
            Assert.Throws<ArgumentOutOfRangeException>(
                () => new Coordinates(-91m, 14.29m)
            );
        }

        [Fact]
        public void Constructor_WithLongitudeAbove180_ThrowsException()
        {
            Assert.Throws<ArgumentOutOfRangeException>(
                () => new Coordinates(48.30m, 181m)
            );
        }

        [Fact]
        public void Constructor_WithBoundaryValues_CreatesObject()
        {
            var coordinates = new Coordinates(-90m, 180m);

            Assert.Equal(-90m, coordinates.Latitude);
            Assert.Equal(180m, coordinates.Longitude);
        }
    }
}
