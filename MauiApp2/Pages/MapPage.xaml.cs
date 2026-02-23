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
    public partial class MapPage : ContentPage
    {
        readonly LocationDatabase _db;
        readonly LocationTrackerService _tracker;
        const int MaxVisiblePins = 100;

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

        private async void MapPage_Loaded(object? sender, EventArgs e)
        {
            await RefreshMapAsync();
            MainThread.BeginInvokeOnMainThread(() =>
            {
                StartButton.IsEnabled = !_tracker.IsTracking;
                StopButton.IsEnabled = _tracker.IsTracking;
            });
        }

        private void MapPage_Unloaded(object? sender, EventArgs e)
        {
            _tracker.LogMessage -= Tracker_LogMessage;
        }

        private void Tracker_LogMessage(object? sender, string message)
        {
            MainThread.BeginInvokeOnMainThread(() =>
            {
                // Log to console or UI (optional: add status label)
                System.Diagnostics.Debug.WriteLine($"[Tracker] {message}");
            });
        }

        async System.Threading.Tasks.Task RefreshMapAsync()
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
                    // Sample pins evenly across the entire dataset
                    var step = points.Count / MaxVisiblePins;
                    for (int i = 0; i < points.Count; i += step)
                    {
                        AddPin(points[i]);
                    }
                    // Always add the last point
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
