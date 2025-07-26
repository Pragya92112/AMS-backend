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
            using var cmd = new MySqlCommand("USP_GetAllLocations", conn)
            {
                CommandType = System.Data.CommandType.StoredProcedure
            };
            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(MapToLocation(reader));
            }
            return list;
        }

        public Location GetLocationById(int id)
        {
            Location location = null;
            using var conn = new MySqlConnection(_connStr);
            using var cmd = new MySqlCommand("USP_GetLocationById", conn)
            {
                CommandType = System.Data.CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("p_ID", id);
            conn.Open();
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                location = MapToLocation(reader);
            }
            return location;
        }

        public bool AddLocation(Location location)
        {
            using var conn = new MySqlConnection(_connStr);
            using var cmd = new MySqlCommand("USP_AddLocation", conn)
            {
                CommandType = System.Data.CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("p_LocationCode", location.LocationCode);
            cmd.Parameters.AddWithValue("p_LocationName", location.LocationName);
            cmd.Parameters.AddWithValue("p_Latitude", location.Latitude ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("p_Longitude", location.Longitude ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("p_Floor", location.Floor ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("p_IsActive", location.IsActive);
            conn.Open();
            using var reader = cmd.ExecuteReader();
            return reader.Read() && Convert.ToInt32(reader["Success"]) == 1;
        }

        public bool UpdateLocation(Location location)
        {
            using var conn = new MySqlConnection(_connStr);
            using var cmd = new MySqlCommand("USP_UpdateLocation", conn)
            {
                CommandType = System.Data.CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("p_ID", location.ID);
            cmd.Parameters.AddWithValue("p_LocationCode", location.LocationCode);
            cmd.Parameters.AddWithValue("p_LocationName", location.LocationName);
            cmd.Parameters.AddWithValue("p_Latitude", location.Latitude ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("p_Longitude", location.Longitude ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("p_Floor", location.Floor ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("p_IsActive", location.IsActive);
            conn.Open();
            using var reader = cmd.ExecuteReader();
            return reader.Read() && Convert.ToInt32(reader["Success"]) == 1;
        }

        public bool DeleteLocation(int id)
        {
            using var conn = new MySqlConnection(_connStr);
            using var cmd = new MySqlCommand("USP_DeleteLocation", conn)
            {
                CommandType = System.Data.CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("p_ID", id);
            conn.Open();
            using var reader = cmd.ExecuteReader();
            return reader.Read() && Convert.ToInt32(reader["Success"]) == 1;
        }

        private Location MapToLocation(MySqlDataReader reader)
        {
            return new Location
            {
                ID = Convert.ToInt32(reader["ID"]),
                LocationCode = reader["LocationCode"].ToString(),
                LocationName = reader["LocationName"].ToString(),
                Latitude = reader["Latitude"] == DBNull.Value ? null : Convert.ToDecimal(reader["Latitude"]),
                Longitude = reader["Longitude"] == DBNull.Value ? null : Convert.ToDecimal(reader["Longitude"]),
                Floor = reader["Floor"]?.ToString(),
                IsActive = Convert.ToBoolean(reader["IsActive"])
            };
        }
    }
}
//Pragya 