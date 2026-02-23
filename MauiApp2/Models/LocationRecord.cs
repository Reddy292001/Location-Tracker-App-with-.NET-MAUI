using System;
using SQLite;

namespace MauiApp2.Models
{
    [Table("LocationRecord")]
    public class LocationRecord
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        [Indexed]
        public double Latitude { get; set; }

        [Indexed]
        public double Longitude { get; set; }

        [Indexed]
        public DateTime Timestamp { get; set; }
    }
}
