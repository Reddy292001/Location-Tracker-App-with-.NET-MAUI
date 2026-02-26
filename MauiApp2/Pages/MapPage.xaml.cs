using System;
using System.Linq;
using System.Collections.Generic;
using MauiApp2.Data;
using MauiApp2.Models;
using MauiApp2.Services;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Maps;
using Microsoft.Maui.Controls.Maps;
using Color = Microsoft.Maui.Graphics.Color;

namespace MauiApp2.Pages
{
    /// <summary>
    /// MapPage displays a map of tracked locations with polyline visualization.
    /// Allows users to start/stop location tracking and view the tracking history on the map.
    /// </summary>
    public partial class MapPage : ContentPage
    {
        /// <summary>Database instance for retrieving stored location records</summary>
        readonly LocationDatabase _db;

        /// <summary>Service for managing location tracking operations</summary>
        readonly LocationTrackerService _tracker;

        /// <summary>Maximum number of pins to display on the map to maintain performance</summary>
        const int MaxVisiblePins = 100;

        /// <summary>
        /// Initializes a new instance of MapPage with required dependencies.
        /// </summary>
        /// <param name=\"db\">The location database</param>
        /// <param name=\"tracker\">The location tracker service</param>
        public MapPage(LocationDatabase db, LocationTrackerService tracker)
        {
            InitializeComponent();
            _db = db;
            _tracker = tracker;
            Loaded += MapPage_Loaded;
            Unloaded += MapPage_Unloaded;

            // Subscribe to tracker events
            _tracker.LogMessage += Tracker_LogMessage;
        }

        /// <summary>
        /// Handles the page loaded event. Refreshes the map display and updates button states.
        /// </summary>
        private async void MapPage_Loaded(object? sender, EventArgs e)
        {
            await RefreshMapAsync();
            MainThread.BeginInvokeOnMainThread(() =>
            {
                StartButton.IsEnabled = !_tracker.IsTracking;
                StopButton.IsEnabled = _tracker.IsTracking;
            });
        }

        /// <summary>
        /// Handles the page unloaded event. Unsubscribes from tracker events.
        /// </summary>
        private void MapPage_Unloaded(object? sender, EventArgs e)
        {
            _tracker.LogMessage -= Tracker_LogMessage;
        }

        /// <summary>
        /// Handles tracker log messages and displays them in the debug console.
        /// </summary>
        /// <param name=\"sender\">The event sender</param>
        /// <param name=\"message\">The log message from the tracker</param>
        private void Tracker_LogMessage(object? sender, string message)
        {
            MainThread.BeginInvokeOnMainThread(() =>
            {
                // Log to console or UI (optional: add status label)
                System.Diagnostics.Debug.WriteLine($"[Tracker] {message}");
            });
        }

        /// <summary>
        /// Refreshes the map display by loading all location records and updating the visualization.
        /// Draws a polyline for the complete tracking path and adds intelligently sampled pins.
        /// </summary>
        private async System.Threading.Tasks.Task RefreshMapAsync()
        {
            try
            {
                MainMap.MapElements.Clear();
                MainMap.Pins.Clear();

                var points = await _db.GetAllAsync();
                if (points == null || points.Count == 0)
                    return;

                // Center map on last point
                var last = points.Last();
                MainMap.MoveToRegion(MapSpan.FromCenterAndRadius(
                    new Location(last.Latitude, last.Longitude), 
                    Distance.FromKilometers(2)));

                // Draw polyline for the entire path
                try
                {
                    var poly = new Microsoft.Maui.Controls.Maps.Polyline
                    {
                        StrokeColor = Color.FromArgb("#FF4A90E2"),
                        StrokeWidth = 6
                    };

                    foreach (var p in points)
                    {
                        poly.Geopath.Add(new Location(p.Latitude, p.Longitude));
                    }

                    MainMap.MapElements.Add(poly);
                }
                catch
                {
                    System.Diagnostics.Debug.WriteLine("Polyline not supported on this platform");
                }

                // Add pins with smart sampling to avoid performance issues
                AddSmartPins(points);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error refreshing map: {ex.Message}");
            }
        }

        /// <summary>
        /// Intelligently samples and adds pins to the map based on the number of tracked points.
        /// If the number of points exceeds MaxVisiblePins, it samples evenly spaced points.
        /// </summary>
        /// <param name="points">The complete list of location records</param>
        private void AddSmartPins(List<LocationRecord> points)
        {
            try
            {
                MainMap.Pins.Clear();

                if (points.Count <= MaxVisiblePins)
                {
                    // Show all points if count is manageable
                    foreach (var p in points)
                    {
                        AddPin(p);
                    }
                }
                else
                {
                    // Sample pins evenly across the entire dataset to avoid performance degradation
                    var step = points.Count / MaxVisiblePins;
                    for (int i = 0; i < points.Count; i += step)
                    {
                        AddPin(points[i]);
                    }
                    // Always add the last point to show current location
                    AddPin(points.Last());
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error adding pins: {ex.Message}");
            }
        }

        private void AddPin(LocationRecord location)
        {
            try
            {
                var pin = new Microsoft.Maui.Controls.Maps.Pin
                {
                    Location = new Location(location.Latitude, location.Longitude),
                    Label = location.Timestamp.ToLocalTime().ToString("g"),
                    Address = $"{location.Latitude:F4}, {location.Longitude:F4}"
                };
                MainMap.Pins.Add(pin);
            }
            catch
            {
                // Ignore individual pin errors
            }
        }

        /// <summary>
        /// Handles the Start Tracking button click event.
        /// Initiates location tracking with 3-second update interval.
        /// </summary>
        private async void OnStartClicked(object sender, EventArgs e)
        {
            if (!_tracker.IsTracking)
            {
                _ = _tracker.StartAsync(TimeSpan.FromSeconds(3));
                StartButton.IsEnabled = false;
                StopButton.IsEnabled = true;
            }
        }

        private void OnStopClicked(object sender, EventArgs e)
        {
            _tracker.Stop();
            StartButton.IsEnabled = true;
            StopButton.IsEnabled = false;
        }

        private async void OnRefreshClicked(object sender, EventArgs e)
        {
            await RefreshMapAsync();
        }
    }
}
