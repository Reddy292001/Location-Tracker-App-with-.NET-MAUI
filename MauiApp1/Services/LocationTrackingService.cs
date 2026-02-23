using Microsoft.Maui.Devices.Sensors;
using LocationTrackingApp.Models;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace LocationTrackingApp.Services
{
    /// <summary>
    /// Service for tracking device location using GPS
    /// Follows .NET MAUI geolocation best practices [[17]][[19]][[21]]
    /// </summary>
    public class LocationTrackingService
    {
        private readonly DatabaseService _databaseService;
        private CancellationTokenSource _cancellationTokenSource;
        private bool _isTracking = false;
        private readonly TimeSpan _updateInterval;

        /// <summary>
        /// Event raised when a new location is recorded
        /// </summary>
        public event EventHandler<LocationPoint> LocationRecorded;

        /// <summary>
        /// Event raised when tracking status changes
        /// </summary>
        public event EventHandler<bool> TrackingStatusChanged;

        /// <summary>
        /// Gets whether tracking is currently active
        /// </summary>
        public bool IsTracking => _isTracking;

        /// <summary>
        /// Constructor
        /// </summary>
        public LocationTrackingService(DatabaseService databaseService, int updateIntervalSeconds = 10)
        {
            _databaseService = databaseService;
            _updateInterval = TimeSpan.FromSeconds(updateIntervalSeconds);
        }

        /// <summary>
        /// Starts location tracking
        /// </summary>
        public async Task StartTrackingAsync()
        {
            if (_isTracking)
                return;

            // Check if location permissions are granted
            var status = await Permissions.CheckStatusAsync<Permissions.LocationWhenInUse>();

            if (status != PermissionStatus.Granted)
            {
                status = await Permissions.RequestAsync<Permissions.LocationWhenInUse>();

                if (status != PermissionStatus.Granted)
                {
                    throw new UnauthorizedAccessException("Location permissions are required for tracking.");
                }
            }

            _isTracking = true;
            _cancellationTokenSource = new CancellationTokenSource();
            TrackingStatusChanged?.Invoke(this, true);

            // Start tracking in background task
            _ = TrackLocationAsync(_cancellationTokenSource.Token);
        }

        /// <summary>
        /// Stops location tracking
        /// </summary>
        public async Task StopTrackingAsync()
        {
            if (!_isTracking)
                return;

            _cancellationTokenSource?.Cancel();
            _isTracking = false;
            TrackingStatusChanged?.Invoke(this, false);
        }

        /// <summary>
        /// Continuously tracks location at specified intervals
        /// </summary>
        private async Task TrackLocationAsync(CancellationToken cancellationToken)
        {
            try
            {
                while (!cancellationToken.IsCancellationRequested)
                {
                    try
                    {
                        // Get current location
                        var location = await Geolocation.GetLastKnownLocationAsync();

                        if (location == null)
                        {
                            location = await Geolocation.GetLocationAsync(new GeolocationRequest
                            {
                                DesiredAccuracy = GeolocationAccuracy.Medium,
                                Timeout = TimeSpan.FromSeconds(10)
                            }, cancellationToken);
                        }

                        if (location != null)
                        {
                            // Create location point
                            var locationPoint = new LocationPoint(
                                location.Latitude,
                                location.Longitude,
                                location.Accuracy,
                                location.Altitude
                            );

                            // Save to database
                            await _databaseService.SaveLocationAsync(locationPoint);

                            // Raise event
                            LocationRecorded?.Invoke(this, locationPoint);
                        }
                    }
                    catch (Exception ex)
                    {
                        // Log error but continue tracking
                        System.Diagnostics.Debug.WriteLine($"Location tracking error: {ex.Message}");
                    }

                    // Wait for next update
                    await Task.Delay(_updateInterval, cancellationToken);
                }
            }
            catch (OperationCanceledException)
            {
                // Expected when stopping tracking
                System.Diagnostics.Debug.WriteLine("Location tracking cancelled.");
            }
        }

        /// <summary>
        /// Gets current location once
        /// </summary>
        public async Task<Location> GetCurrentLocationAsync()
        {
            var location = await Geolocation.GetLastKnownLocationAsync();

            if (location == null)
            {
                location = await Geolocation.GetLocationAsync(new GeolocationRequest
                {
                    DesiredAccuracy = GeolocationAccuracy.Medium,
                    Timeout = TimeSpan.FromSeconds(10)
                });
            }

            return location;
        }
    }
}