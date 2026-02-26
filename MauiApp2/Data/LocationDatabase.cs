using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using MauiApp2.Models;
using Microsoft.Maui.Storage;
using SQLite;

namespace MauiApp2.Data
{
    /// <summary>
    /// LocationDatabase handles all database operations for storing and retrieving location records.
    /// Uses SQLite for persistent local storage of GPS coordinates.
    /// </summary>
    public class LocationDatabase
    {
        /// <summary>Asynchronous connection to the SQLite database</summary>
        readonly SQLiteAsyncConnection _db;

        /// <summary>Maximum number of records to retrieve per query to prevent memory issues</summary>
        const int MaxRecordsPerQuery = 5000;

        /// <summary>
        /// Initializes the LocationDatabase and creates the LocationRecord table if it doesn't exist.
        /// Database file is stored in the app's data directory.
        /// </summary>
        public LocationDatabase()
        {
            var dbPath = Path.Combine(FileSystem.AppDataDirectory, "locations.db3");
            _db = new SQLiteAsyncConnection(dbPath);
            _db.CreateTableAsync<LocationRecord>().Wait();
        }

        /// <summary>
        /// Adds a new location record to the database.
        /// </summary>
        /// <param name="lat">Latitude coordinate</param>
        /// <param name="lon">Longitude coordinate</param>
        /// <param name="when">Timestamp of the location (usually UTC)</param>
        /// <returns>Task representing the async insert operation</returns>
        public Task AddLocationAsync(double lat, double lon, DateTime when)
        {
            var rec = new LocationRecord { Latitude = lat, Longitude = lon, Timestamp = when };
            return _db.InsertAsync(rec);
        }

        /// <summary>
        /// Retrieves all location records from the database, ordered by timestamp.
        /// Results are limited to MaxRecordsPerQuery to manage memory usage.
        /// </summary>
        /// <returns>List of all location records (up to MaxRecordsPerQuery)</returns>
        public async Task<List<LocationRecord>> GetAllAsync()
        {
            return await _db.Table<LocationRecord>()
                .OrderBy(x => x.Timestamp)
                .Take(MaxRecordsPerQuery)
                .ToListAsync();
        }

        /// <summary>
        /// Retrieves location records from the last specified number of minutes.
        /// </summary>
        /// <param name="minutes">Number of minutes to look back (default: 60)</param>
        /// <returns>List of recent location records ordered by timestamp</returns>
        public async Task<List<LocationRecord>> GetRecentAsync(int minutes = 60)
        {
            var since = DateTime.UtcNow.AddMinutes(-minutes);
            return await _db.Table<LocationRecord>()
                .Where(x => x.Timestamp >= since)
                .OrderBy(x => x.Timestamp)
                .ToListAsync();
        }

        /// <summary>
        /// Gets the total number of location records in the database.
        /// </summary>
        /// <returns>Count of all location records</returns>
        public Task<int> GetCountAsync()
        {
            return _db.Table<LocationRecord>().CountAsync();
        }

        /// <summary>
        /// Removes old location records from the database based on age.
        /// Useful for periodic cleanup to manage database size.
        /// </summary>
        /// <param name="daysOld">Age threshold in days (default: 30)</param>
        /// <returns>Task representing the async delete operation</returns>
        public async Task ClearOldRecordsAsync(int daysOld = 30)
        {
            var cutoff = DateTime.UtcNow.AddDays(-daysOld);
            await _db.ExecuteAsync("DELETE FROM LocationRecord WHERE Timestamp < ?", cutoff);
        }
    }
}
