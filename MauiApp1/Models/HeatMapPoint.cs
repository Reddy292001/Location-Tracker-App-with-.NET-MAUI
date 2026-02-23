using System;

namespace LocationTrackingApp.Models
{
    /// <summary>
    /// Represents a point with heat intensity for visualization
    /// </summary>
    public class HeatMapPoint
    {
        /// <summary>
        /// Latitude coordinate
        /// </summary>
        public double Latitude { get; set; }

        /// <summary>
        /// Longitude coordinate
        /// </summary>
        public double Longitude { get; set; }

        /// <summary>
        /// Intensity value (0-1) representing concentration
        /// </summary>
        public double Intensity { get; set; }

        /// <summary>
        /// Number of visits at this location
        /// </summary>
        public int VisitCount { get; set; }

        /// <summary>
        /// Constructor
        /// </summary>
        public HeatMapPoint(double latitude, double longitude, int visitCount, double intensity)
        {
            Latitude = latitude;
            Longitude = longitude;
            VisitCount = visitCount;
            Intensity = intensity;
        }
    }
}