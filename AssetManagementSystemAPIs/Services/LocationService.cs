using AssetManagementSystemAPIs.Entities;
using AssetManagementSystemAPIs.Interfaces;
using Microsoft.Extensions.Configuration;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;

namespace AssetManagementSystemAPIs.Services
{
    public class LocationService : ILocationService
    {
        private readonly string _connStr;

        public LocationService(IConfiguration configuration)
        {
            _connStr = configuration.GetConnectionString("MySqlConn");
        }

        public IEnumerable<Location> GetAllLocations()
        {
            var list = new List<Location>();
            using var conn = new MySqlConnection(_connStr);
            using var cmd = new MySqlCommand("SELECT * FROM Location ", conn);
            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new Location
                {
                    ID = Convert.ToInt32(reader["ID"]),
                    LocationCode = reader["LocationCode"].ToString(),
                    LocationName = reader["LocationName"].ToString(),
                    Latitude = reader["Latitude"] == DBNull.Value ? null : Convert.ToDecimal(reader["Latitude"]),
                    Longitude = reader["Longitude"] == DBNull.Value ? null : Convert.ToDecimal(reader["Longitude"]),
                    Floor = reader["Floor"].ToString(),
                    IsActive = Convert.ToBoolean(reader["IsActive"])
                });
            }
            return list;
        }

        public Location GetLocationById(int id)
        {
            Location location = null;
            using var conn = new MySqlConnection(_connStr);
            using var cmd = new MySqlCommand("SELECT * FROM Location WHERE ID = @ID", conn);
            cmd.Parameters.AddWithValue("@ID", id);
            conn.Open();
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                location = new Location
                {
                    ID = Convert.ToInt32(reader["ID"]),
                    LocationCode = reader["LocationCode"].ToString(),
                    LocationName = reader["LocationName"].ToString(),
                    Latitude = reader["Latitude"] == DBNull.Value ? null : Convert.ToDecimal(reader["Latitude"]),
                    Longitude = reader["Longitude"] == DBNull.Value ? null : Convert.ToDecimal(reader["Longitude"]),
                    Floor = reader["Floor"].ToString(),
                    IsActive = Convert.ToBoolean(reader["IsActive"])
                };
            }
            return location;
        }

        public bool AddLocation(Location location)
        {
            using var conn = new MySqlConnection(_connStr);
            using var cmd = new MySqlCommand(@"INSERT INTO Location 
                (LocationCode, LocationName, Latitude, Longitude, Floor, IsActive) 
                VALUES 
                (@LocationCode, @LocationName, @Latitude, @Longitude, @Floor, @IsActive)", conn);

            cmd.Parameters.AddWithValue("@LocationCode", location.LocationCode);
            cmd.Parameters.AddWithValue("@LocationName", location.LocationName);
            cmd.Parameters.AddWithValue("@Latitude", location.Latitude ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@Longitude", location.Longitude ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@Floor", location.Floor);
            cmd.Parameters.AddWithValue("@IsActive", location.IsActive);
            conn.Open();
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool UpdateLocation(Location location)
        {
            using var conn = new MySqlConnection(_connStr);
            using var cmd = new MySqlCommand(@"UPDATE Location SET 
                LocationCode = @LocationCode,
                LocationName = @LocationName,
                Latitude = @Latitude,
                Longitude = @Longitude,
                Floor = @Floor,
                IsActive = @IsActive 
                WHERE ID = @ID", conn);

            cmd.Parameters.AddWithValue("@LocationCode", location.LocationCode);
            cmd.Parameters.AddWithValue("@LocationName", location.LocationName);
            cmd.Parameters.AddWithValue("@Latitude", location.Latitude ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@Longitude", location.Longitude ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@Floor", location.Floor);
            cmd.Parameters.AddWithValue("@IsActive", location.IsActive);
            cmd.Parameters.AddWithValue("@ID", location.ID);
            conn.Open();
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool DeleteLocation(int id)
        {
            try
            {
                using (var conn = new MySqlConnection(_connStr))
                {
                    conn.Open();

                    using (var cmd = new MySqlCommand("DELETE FROM Location WHERE ID = @ID", conn))
                    {
                        cmd.Parameters.AddWithValue("@ID", id);

                        int rowsAffected = cmd.ExecuteNonQuery();
                        return rowsAffected > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                // Optionally log the exception
                // _logger.LogError(ex, $"Error deleting location with ID: {id}", ex);
                throw;
            }
        }

    }
}


//pragya