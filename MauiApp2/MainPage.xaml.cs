using System;
using Microsoft.Maui.Controls;

namespace MauiApp2
{
    /// <summary>
    /// MainPage serves as the initial home page of the application.
    /// It demonstrates basic button click handling functionality.
    /// </summary>
    public partial class MainPage : ContentPage
    {
        /// <summary>Counter to track button clicks</summary>
        int count = 0;

        /// <summary>Initializes the MainPage and loads the XAML layout</summary>
        public MainPage()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Handles button click events and updates the counter
        /// </summary>
        /// <param name="sender">The button that triggered the event</param>
        /// <param name="e">Event arguments</param>
        private void OnCounterClicked(object sender, EventArgs e)
        {
            count++;
            // Example: update UI or handle click
        }
    }
}
