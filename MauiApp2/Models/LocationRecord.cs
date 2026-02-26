using System;
using SQLite;

namespace MauiApp2.Models
{
    /// <summary>
    /// LocationRecord represents a single GPS coordinate with timestamp.
    /// Used to store location data in the SQLite database.
    /// </summary>
    [Table("LocationRecord")]
    public class LocationRecord
    {
        /// <summary>Unique identifier for each location record</summary>
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        /// <summary>Latitude coordinate of the recorded location</summary>
        [Indexed]
        public double Latitude { get; set; }

        /// <summary>Longitude coordinate of the recorded location</summary>
        [Indexed]
        public double Longitude { get; set; }

        /// <summary>Timestamp when the location was recorded (UTC)</summary>
        [Indexed]
        public DateTime Timestamp { get; set; }
    }
}
