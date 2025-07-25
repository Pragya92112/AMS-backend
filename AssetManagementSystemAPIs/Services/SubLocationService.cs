using AssetManagementSystemAPIs.Entities;
using AssetManagementSystemAPIs.Interfaces;
using Microsoft.Extensions.Configuration;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;

namespace AssetManagementSystemAPIs.Services
{
    public class SubLocationService : ISubLocationService
    {
        private readonly string _connStr;

        public SubLocationService(IConfiguration configuration)
        {
            _connStr = configuration.GetConnectionString("MySqlConn");
        }

        public IEnumerable<SubLocation> GetAllSubLocations()
        {
            var list = new List<SubLocation>();
            using var conn = new MySqlConnection(_connStr);
            using var cmd = new MySqlCommand("SELECT * FROM SubLocation WHERE IsActive = TRUE", conn);
            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new SubLocation
                {
                    ID = Convert.ToInt32(reader["ID"]),
                    LocationID = Convert.ToInt32(reader["LocationID"]),
                    Code = reader["Code"].ToString(),
                    SubLocationName = reader["SubLocationName"].ToString(),
                    Latitude = reader["Latitude"] == DBNull.Value ? null : Convert.ToDecimal(reader["Latitude"]),
                    Longitude = reader["Longitude"] == DBNull.Value ? null : Convert.ToDecimal(reader["Longitude"]),
                    Floor = reader["Floor"].ToString(),
                    IsActive = Convert.ToBoolean(reader["IsActive"])
                });
            }
            return list;
        }

        public SubLocation GetSubLocationById(int id)
        {
            SubLocation subLocation = null;
            using var conn = new MySqlConnection(_connStr);
            using var cmd = new MySqlCommand("SELECT * FROM SubLocation WHERE ID = @ID", conn);
            cmd.Parameters.AddWithValue("@ID", id);
            conn.Open();
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                subLocation = new SubLocation
                {
                    ID = Convert.ToInt32(reader["ID"]),
                    LocationID = Convert.ToInt32(reader["LocationID"]),
                    Code = reader["Code"].ToString(),
                    SubLocationName = reader["SubLocationName"].ToString(),
                    Latitude = reader["Latitude"] == DBNull.Value ? null : Convert.ToDecimal(reader["Latitude"]),
                    Longitude = reader["Longitude"] == DBNull.Value ? null : Convert.ToDecimal(reader["Longitude"]),
                    Floor = reader["Floor"].ToString(),
                    IsActive = Convert.ToBoolean(reader["IsActive"])
                };
            }
            return subLocation;
        }

        public bool AddSubLocation(SubLocation subLocation)
        {
            using var conn = new MySqlConnection(_connStr);
            using var cmd = new MySqlCommand(@"
                INSERT INTO SubLocation 
                (LocationID, Code, SubLocationName, Latitude, Longitude, Floor, IsActive)
                VALUES 
                (@LocationID, @Code, @SubLocationName, @Latitude, @Longitude, @Floor, @IsActive)", conn);

            cmd.Parameters.AddWithValue("@LocationID", subLocation.LocationID);
            cmd.Parameters.AddWithValue("@Code", subLocation.Code);
            cmd.Parameters.AddWithValue("@SubLocationName", subLocation.SubLocationName);
            cmd.Parameters.AddWithValue("@Latitude", subLocation.Latitude ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@Longitude", subLocation.Longitude ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@Floor", subLocation.Floor);
            cmd.Parameters.AddWithValue("@IsActive", subLocation.IsActive);

            conn.Open();
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool UpdateSubLocation(SubLocation subLocation)
        {
            using var conn = new MySqlConnection(_connStr);
            using var cmd = new MySqlCommand(@"
                UPDATE SubLocation SET 
                    LocationID = @LocationID,
                    Code = @Code,
                    SubLocationName = @SubLocationName,
                    Latitude = @Latitude,
                    Longitude = @Longitude,
                    Floor = @Floor,
                    IsActive = @IsActive
                WHERE ID = @ID", conn);

            cmd.Parameters.AddWithValue("@LocationID", subLocation.LocationID);
            cmd.Parameters.AddWithValue("@Code", subLocation.Code);
            cmd.Parameters.AddWithValue("@SubLocationName", subLocation.SubLocationName);
            cmd.Parameters.AddWithValue("@Latitude", subLocation.Latitude ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@Longitude", subLocation.Longitude ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@Floor", subLocation.Floor);
            cmd.Parameters.AddWithValue("@IsActive", subLocation.IsActive);
            cmd.Parameters.AddWithValue("@ID", subLocation.ID);

            conn.Open();
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool DeleteSubLocation(int id)
        {
            using var conn = new MySqlConnection(_connStr);
            using var cmd = new MySqlCommand("UPDATE SubLocation SET IsActive = FALSE WHERE ID = @ID", conn);
            cmd.Parameters.AddWithValue("@ID", id);
            conn.Open();
            return cmd.ExecuteNonQuery() > 0;
        }
    }
}


//pragya