using LocationTrackingApp.Helpers;
using LocationTrackingApp.Models;
using LocationTrackingApp.Services;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Maps;
using Microsoft.Maui.Maps;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace LocationTrackingApp
{
    /// <summary>
    /// Main page for location tracking and heat map visualization
    /// </summary>
    public partial class MainPage : ContentPage
    {
        private readonly DatabaseService _databaseService;
        private readonly LocationTrackingService _locationService;
        private List<LocationPoint> _allLocations;
        private bool _isShowingHeatMap = false;

        /// <summary>
        /// Constructor
        /// </summary>
        public MainPage()
        {
            InitializeComponent();

            // Initialize database service
            var dbPath = FileSystem.AppDataDirectory;
            _databaseService = new DatabaseService(dbPath);

            // Initialize location tracking service
            _locationService = new LocationTrackingService(_databaseService, updateIntervalSeconds: 10);

            // Subscribe to events
            _locationService.LocationRecorded += OnLocationRecorded;
            _locationService.TrackingStatusChanged += OnTrackingStatusChanged;

            // Load existing locations
            LoadLocationsAsync();
        }

        /// <summary>
        /// Loads existing locations from database
        /// </summary>
        private async Task LoadLocationsAsync()
        {
            try
            {
                _allLocations = await _databaseService.GetAllLocationsAsync();
                UpdateLocationCount();

                if (_allLocations.Count > 0)
                {
                    // Center map on first location
                    var firstLocation = _allLocations[0];
                    map.MoveToRegion(
                        MapSpan.FromCenterAndRadius(
                            new Location(firstLocation.Latitude, firstLocation.Longitude),
                            Distance.FromKilometers(5)));
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", $"Failed to load locations: {ex.Message}", "OK");
            }
        }

        /// <summary>
        /// Event handler for location recorded
        /// </summary>
        private void OnLocationRecorded(object sender, LocationPoint location)
        {
            MainThread.BeginInvokeOnMainThread(() =>
            {
                _allLocations.Add(location);
                UpdateLocationCount();

                // Add pin to map
                var pin = new Pin
                {
                    Location = new Location(location.Latitude, location.Longitude),
                    Label = $"Location {_allLocations.Count}",
                    Address = location.Timestamp.ToString("HH:mm:ss")
                };

                map.Pins.Add(pin);

                // Move map to new location
                map.MoveToRegion(
                    MapSpan.FromCenterAndRadius(
                        new Location(location.Latitude, location.Longitude),
                        Distance.FromKilometers(1)));
            });
        }

        /// <summary>
        /// Event handler for tracking status changed
        /// </summary>
        private void OnTrackingStatusChanged(object sender, bool isTracking)
        {
            MainThread.BeginInvokeOnMainThread(() =>
            {
                btnStartTracking.IsEnabled = !isTracking;
                btnStopTracking.IsEnabled = isTracking;
                lblStatus.Text = isTracking ? "Status: Tracking active" : "Status: Not tracking";
            });
        }

        /// <summary>
        /// Start tracking button click handler
        /// </summary>
        private async void OnStartTrackingClicked(object sender, EventArgs e)
        {
            try
            {
                await _locationService.StartTrackingAsync();
            }
            catch (UnauthorizedAccessException ex)
            {
                await DisplayAlert("Permission Denied", ex.Message, "OK");
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", $"Failed to start tracking: {ex.Message}", "OK");
            }
        }

        /// <summary>
        /// Stop tracking button click handler
        /// </summary>
        private async void OnStopTrackingClicked(object sender, EventArgs e)
        {
            try
            {
                await _locationService.StopTrackingAsync();
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", $"Failed to stop tracking: {ex.Message}", "OK");
            }
        }

        /// <summary>
        /// Show heat map button click handler
        /// </summary>
        private async void OnShowHeatMapClicked(object sender, EventArgs e)
        {
            try
            {
                if (_isShowingHeatMap)
                {
                    // Clear heat map overlays (pins for now)
                    // In production, you'd use custom map overlays
                    await DisplayAlert("Info", "Heat map visualization requires custom map overlay implementation. " +
                                              "Current implementation shows location pins. For production heat maps, " +
                                              "consider using third-party libraries like Syncfusion or Telerik.", "OK");
                }
                else
                {
                    // Generate and display heat map
                    await DisplayHeatMapAsync();
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", $"Failed to show heat map: {ex.Message}", "OK");
            }
        }

        /// <summary>
        /// Displays heat map visualization
        /// </summary>
        private async Task DisplayHeatMapAsync()
        {
            // Generate heat map points
            var heatMapPoints = HeatMapCalculator.GenerateHeatMap(_allLocations);

            // Clear existing pins
            map.Pins.Clear();

            // Add heat map markers with color-coded intensity
            foreach (var point in heatMapPoints)
            {
                var color = HeatMapCalculator.IntensityToColor(point.Intensity);

                var pin = new Pin
                {
                    Location = new Location(point.Latitude, point.Longitude),
                    Label = $"Visits: {point.VisitCount}",
                    Address = $"Intensity: {point.Intensity:P0}"
                };

                map.Pins.Add(pin);
            }

            // Fit map to show all points
            if (heatMapPoints.Count > 0)
            {
                var minLat = heatMapPoints.Min(p => p.Latitude);
                var maxLat = heatMapPoints.Max(p => p.Latitude);
                var minLon = heatMapPoints.Min(p => p.Longitude);
                var maxLon = heatMapPoints.Max(p => p.Longitude);

                var centerLat = (minLat + maxLat) / 2;
                var centerLon = (minLon + maxLon) / 2;

                var latDiff = Math.Abs(maxLat - minLat);
                var lonDiff = Math.Abs(maxLon - minLon);
                var radius = Math.Max(latDiff, lonDiff) * 111 / 2; // Convert to km

                if (radius < 1) radius = 1;

                map.MoveToRegion(
                    MapSpan.FromCenterAndRadius(
                        new Location(centerLat, centerLon),
                        Distance.FromKilometers(radius * 1.5)));
            }

            _isShowingHeatMap = true;
        }

        /// <summary>
        /// Updates location count label
        /// </summary>
        private void UpdateLocationCount()
        {
            lblLocationCount.Text = $"Locations recorded: {_allLocations.Count}";
        }

        /// <summary>
        /// Cleanup on page disappearing
        /// </summary>
        protected override async void OnDisappearing()
        {
            base.OnDisappearing();

            if (_locationService.IsTracking)
            {
                await _locationService.StopTrackingAsync();
            }
        }
    }
}