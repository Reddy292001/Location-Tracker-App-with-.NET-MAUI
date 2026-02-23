using LocationTrackingApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LocationTrackingApp.Helpers
{
    /// <summary>
    /// Calculates heat map intensity from location points
    /// Implements spatial clustering algorithm
    /// </summary>
    public static class HeatMapCalculator
    {
        /// <summary>
        /// Generates heat map points from location data
        /// </summary>
        public static List<HeatMapPoint> GenerateHeatMap(List<LocationPoint> locations, double radiusKm = 0.5)
        {
            if (locations == null || locations.Count == 0)
                return new List<HeatMapPoint>();

            // Group nearby locations into clusters
            var clusters = ClusterLocations(locations, radiusKm);

            // Calculate intensity for each cluster
            var heatMapPoints = new List<HeatMapPoint>();
            int maxCount = clusters.Max(c => c.Value.Count);

            foreach (var cluster in clusters)
            {
                var center = CalculateCentroid(cluster.Value);
                int count = cluster.Value.Count;

                // Normalize intensity between 0 and 1
                double intensity = (double)count / maxCount;

                heatMapPoints.Add(new HeatMapPoint(
                    center.Latitude,
                    center.Longitude,
                    count,
                    intensity
                ));
            }

            return heatMapPoints;
        }

        /// <summary>
        /// Clusters locations based on proximity
        /// </summary>
        private static Dictionary<string, List<LocationPoint>> ClusterLocations(
            List<LocationPoint> locations, double radiusKm)
        {
            var clusters = new Dictionary<string, List<LocationPoint>>();

            foreach (var location in locations)
            {
                // Create grid key for spatial indexing
                string gridKey = GetGridKey(location, radiusKm);

                if (!clusters.ContainsKey(gridKey))
                {
                    clusters[gridKey] = new List<LocationPoint>();
                }

                clusters[gridKey].Add(location);
            }

            return clusters;
        }

        /// <summary>
        /// Generates a grid key for spatial indexing
        /// </summary>
        private static string GetGridKey(LocationPoint location, double radiusKm)
        {
            // Convert radius to degrees (approximate)
            double degreeRadius = radiusKm / 111.0; // 1 degree ≈ 111 km

            int latGrid = (int)(location.Latitude / degreeRadius);
            int lonGrid = (int)(location.Longitude / degreeRadius);

            return $"{latGrid}_{lonGrid}";
        }

        /// <summary>
        /// Calculates the centroid of a group of locations
        /// </summary>
        private static (double Latitude, double Longitude) CalculateCentroid(List<LocationPoint> points)
        {
            double totalLat = 0;
            double totalLon = 0;

            foreach (var point in points)
            {
                totalLat += point.Latitude;
                totalLon += point.Longitude;
            }

            return (totalLat / points.Count, totalLon / points.Count);
        }

        /// <summary>
        /// Converts intensity to color (blue to red gradient)
        /// </summary>
        public static string IntensityToColor(double intensity)
        {
            // Intensity 0-1 maps to blue-red gradient
            // Low intensity: Blue (0, 0, 255)
            // High intensity: Red (255, 0, 0)

            int r = (int)(intensity * 255);
            int b = (int)((1 - intensity) * 255);
            int g = 0;

            // Return ARGB format with 50% transparency
            return $"#80{r:X2}{g:X2}{b:X2}";
        }
    }
}