using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using MauiApp2.Models;
using Microsoft.Maui.Storage;
using SQLite;

namespace MauiApp2.Data
{
    public class LocationDatabase
    {
        readonly SQLiteAsyncConnection _db;
        const int MaxRecordsPerQuery = 5000; // Limit to prevent memory issues

        public LocationDatabase()
        {
            var dbPath = Path.Combine(FileSystem.AppDataDirectory, "locations.db3");
            _db = new SQLiteAsyncConnection(dbPath);
            _db.CreateTableAsync<LocationRecord>().Wait();
        }

        public Task AddLocationAsync(double lat, double lon, DateTime when)
        {
            var rec = new LocationRecord { Latitude = lat, Longitude = lon, Timestamp = when };
            return _db.InsertAsync(rec);
        }

        public async Task<List<LocationRecord>> GetAllAsync()
        {
            return await _db.Table<LocationRecord>()
                .OrderBy(x => x.Timestamp)
                .Take(MaxRecordsPerQuery)
                .ToListAsync();
        }

        public async Task<List<LocationRecord>> GetRecentAsync(int minutes = 60)
        {
            var since = DateTime.UtcNow.AddMinutes(-minutes);
            return await _db.Table<LocationRecord>()
                .Where(x => x.Timestamp >= since)
                .OrderBy(x => x.Timestamp)
                .ToListAsync();
        }

        public Task<int> GetCountAsync()
        {
            return _db.Table<LocationRecord>().CountAsync();
        }

        public async Task ClearOldRecordsAsync(int daysOld = 30)
        {
            var cutoff = DateTime.UtcNow.AddDays(-daysOld);
            await _db.ExecuteAsync("DELETE FROM LocationRecord WHERE Timestamp < ?", cutoff);
        }
    }
}
