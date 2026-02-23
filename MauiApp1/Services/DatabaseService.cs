using SQLite;
using LocationTrackingApp.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

namespace LocationTrackingApp.Services
{
    /// <summary>
    /// Database service for SQLite operations
    /// Implements best practices for data access [[10]][[12]][[14]]
    /// </summary>
    public class DatabaseService
    {
        private readonly SQLiteAsyncConnection _database;
        private static bool _isInitialized = false;

        /// <summary>
        /// Constructor - initializes database connection
        /// </summary>
        public DatabaseService(string dbPath)
        {
            var databasePath = Path.Combine(dbPath, "LocationTracking.db3");
            _database = new SQLiteAsyncConnection(databasePath);

            if (!_isInitialized)
            {
                InitializeDatabaseAsync().Wait();
                _isInitialized = true;
            }
        }

        /// <summary>
        /// Initializes database tables
        /// </summary>
        private async Task InitializeDatabaseAsync()
        {
            await _database.CreateTableAsync<LocationPoint>();
        }

        /// <summary>
        /// Saves a location point to the database
        /// </summary>
        public async Task<int> SaveLocationAsync(LocationPoint location)
        {
            return await _database.InsertAsync(location);
        }

        /// <summary>
        /// Retrieves all location points from the database
        /// </summary>
        public async Task<List<LocationPoint>> GetAllLocationsAsync()
        {
            return await _database.Table<LocationPoint>().ToListAsync();
        }

        /// <summary>
        /// Retrieves locations within a date range
        /// </summary>
        public async Task<List<LocationPoint>> GetLocationsByDateRangeAsync(DateTime startDate, DateTime endDate)
        {
            return await _database
                .Table<LocationPoint>()
                .Where(l => l.Timestamp >= startDate && l.Timestamp <= endDate)
                .ToListAsync();
        }

        /// <summary>
        /// Deletes all location records
        /// </summary>
        public async Task<int> DeleteAllLocationsAsync()
        {
            return await _database.DeleteAllAsync<LocationPoint>();
        }

        /// <summary>
        /// Gets location count
        /// </summary>
        public async Task<int> GetLocationCountAsync()
        {
            return await _database.Table<LocationPoint>().CountAsync();
        }
    }
}