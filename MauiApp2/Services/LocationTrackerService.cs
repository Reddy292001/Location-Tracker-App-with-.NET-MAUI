using System;
using System.Threading;
using System.Threading.Tasks;
using MauiApp2.Data;
using Microsoft.Maui.Devices.Sensors;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Devices;

namespace MauiApp2.Services
{
    /// <summary>
    /// LocationTrackerService manages GPS tracking functionality.
    /// Handles permission requests, location acquisition, and distance threshold validation.
    /// </summary>
    public class LocationTrackerService
    {
        /// <summary>Database instance for persisting location records</summary>
        readonly LocationDatabase _db;

        /// <summary>Cancellation token source for stopping the tracking loop</summary>
        CancellationTokenSource? _cts;

        /// <summary>Last recorded location used for distance threshold comparison</summary>
        Location? _lastLocation;

        /// <summary>Minimum distance in meters between recordings to avoid duplicate data points</summary>
        const double MinDistanceThreshold = 10;

        /// <summary>Indicates whether location tracking is currently active</summary>
        public bool IsTracking { get; private set; }

        /// <summary>Event fired with status messages during tracking operations</summary>
        public event EventHandler<string>? LogMessage;

        /// <summary>
        /// Initializes a new instance of LocationTrackerService.
        /// </summary>
        /// <param name="db">The location database for storing records</param>
        public LocationTrackerService(LocationDatabase db)
        {
            _db = db;
        }

        /// <summary>
        /// Starts the location tracking process in a continuous loop.
        /// Requests location permissions before starting and saves locations to the database.
        /// </summary>
        /// <param name=\"interval\">Time interval between location updates (default: 5 seconds)</param>
        /// <returns>Task representing the tracking operation</returns>
        public async Task StartAsync(TimeSpan? interval = null)
        {
            if (IsTracking)
                return;

            // Request permissions first
            var ok = await EnsurePermissionsAsync();
            if (!ok)
            {
                LogMessage?.Invoke(this, "Location permissions not granted");
                return;
            }

            IsTracking = true;
            _cts = new CancellationTokenSource();
            var token = _cts.Token;
            var wait = interval ?? TimeSpan.FromSeconds(5);
            LogMessage?.Invoke(this, "Tracking started");

            while (!token.IsCancellationRequested)
            {
                try
                {
                    var request = new GeolocationRequest(GeolocationAccuracy.Best, TimeSpan.FromSeconds(10));
                    var location = await Geolocation.Default.GetLocationAsync(request, token);
                    if (location != null && ShouldRecordLocation(location))
                    {
                        await _db.AddLocationAsync(location.Latitude, location.Longitude, DateTime.UtcNow);
                        _lastLocation = location;
                        LogMessage?.Invoke(this, $"Location recorded: {location.Latitude:F4}, {location.Longitude:F4}");
                    }
                }
                catch (OperationCanceledException) { break; }
                catch (Exception ex)
                {
                    LogMessage?.Invoke(this, $"Error getting location: {ex.Message}");
                }

                try
                {
                    await Task.Delay(wait, token);
                }
                catch (TaskCanceledException) { break; }
            }

            IsTracking = false;
            LogMessage?.Invoke(this, "Tracking stopped");
        }

        private bool ShouldRecordLocation(Location newLocation)
        {
            if (_lastLocation == null)
                return true;

            // Only record if distance threshold is met (avoid duplicate points)
            var distance = GetDistanceInMeters(_lastLocation, newLocation);
            return distance >= MinDistanceThreshold;
        }

        /// <summary>
        /// Calculates the distance between two geographic locations using the Haversine formula.
        /// </summary>
        /// <param name=\"loc1\">First location coordinate</param>
        /// <param name=\"loc2\">Second location coordinate</param>
        /// <returns>Distance in meters between the two locations</returns>
        private double GetDistanceInMeters(Location loc1, Location loc2)
        {
            // Haversine formula for accurate great-circle distance calculation
            const double R = 6371000; // Earth radius in meters
            var dLat = (loc2.Latitude - loc1.Latitude) * Math.PI / 180;
            var dLon = (loc2.Longitude - loc1.Longitude) * Math.PI / 180;
            var a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                    Math.Cos(loc1.Latitude * Math.PI / 180) * Math.Cos(loc2.Latitude * Math.PI / 180) *
                    Math.Sin(dLon / 2) * Math.Sin(dLon / 2);
            var c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
            return R * c;
        }

        async Task<bool> EnsurePermissionsAsync()
        {
            try
            {
                var status = await Permissions.CheckStatusAsync<Permissions.LocationWhenInUse>();
                if (status != PermissionStatus.Granted)
                    status = await Permissions.RequestAsync<Permissions.LocationWhenInUse>();

                if (status != PermissionStatus.Granted)
                {
                    LogMessage?.Invoke(this, "Location permission denied");
                    return false;
                }

                // On Android try to request background location as well (optional)
                if (DeviceInfo.Platform == DevicePlatform.Android)
                {
                    try
                    {
                        var bg = await Permissions.CheckStatusAsync<Permissions.LocationAlways>();
                        if (bg != PermissionStatus.Granted)
                            bg = await Permissions.RequestAsync<Permissions.LocationAlways>();
                    }
                    catch
                    {
                        LogMessage?.Invoke(this, "Background location permission not available");
                    }
                }

                return true;
            }
            catch (Exception ex)
            {
                LogMessage?.Invoke(this, $"Permission check failed: {ex.Message}");
                return false;
            }
        }

        public void Stop()
        {
            _cts?.Cancel();
            IsTracking = false;
        }
    }
}
