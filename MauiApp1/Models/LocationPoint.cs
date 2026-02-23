using SQLite;
using System;

namespace LocationTrackingApp.Models
{
    /// <summary>
    /// Represents a location point stored in the SQLite database
    /// Follows C# naming conventions and best practices [[11]]
    /// </summary>
    public class LocationPoint
    {
        /// <summary>
        /// Primary key - auto-incremented
        /// </summary>
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        /// <summary>
        /// Latitude coordinate
        /// </summary>
        public double Latitude { get; set; }

        /// <summary>
        /// Longitude coordinate
        /// </summary>
        public double Longitude { get; set; }

        /// <summary>
        /// Accuracy of the location reading in meters
        /// </summary>
        public float Accuracy { get; set; }

        /// <summary>
        /// Altitude in meters
        /// </summary>
        public double Altitude { get; set; }

        /// <summary>
        /// Timestamp when the location was recorded
        /// </summary>
        public DateTime Timestamp { get; set; }

        /// <summary>
        /// Default constructor
        /// </summary>
        public LocationPoint()
        {
            Timestamp = DateTime.UtcNow;
        }

        /// <summary>
        /// Constructor with latitude and longitude
        /// </summary>
        public LocationPoint(double latitude, double longitude, float accuracy = 0, double altitude = 0)
        {
            Latitude = latitude;
            Longitude = longitude;
            Accuracy = accuracy;
            Altitude = altitude;
            Timestamp = DateTime.UtcNow;
        }
    }
}