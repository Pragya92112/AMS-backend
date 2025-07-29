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
            using var cmd = new MySqlCommand("USP_GetAllSubLocations", conn)
            {
                CommandType = System.Data.CommandType.StoredProcedure
            };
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
            using var cmd = new MySqlCommand("USP_GetSubLocationById", conn)
            {
                CommandType = System.Data.CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@p_ID", id);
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
            using var cmd = new MySqlCommand("USP_AddSubLocation", conn)
            {
                CommandType = System.Data.CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@p_LocationID", subLocation.LocationID);
            cmd.Parameters.AddWithValue("@p_Code", subLocation.Code);
            cmd.Parameters.AddWithValue("@p_SubLocationName", subLocation.SubLocationName);
            cmd.Parameters.AddWithValue("@p_Latitude", subLocation.Latitude ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@p_Longitude", subLocation.Longitude ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@p_Floor", subLocation.Floor ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@p_IsActive", subLocation.IsActive);
            conn.Open();
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                var message = reader["Message"].ToString();
                return message == "SubLocation added successfully";
            }
            return false;
        }

        public bool UpdateSubLocation(SubLocation subLocation)
        {
            using var conn = new MySqlConnection(_connStr);
            using var cmd = new MySqlCommand("USP_UpdateSubLocation", conn)
            {
                CommandType = System.Data.CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@p_ID", subLocation.ID);
            cmd.Parameters.AddWithValue("@p_LocationID", subLocation.LocationID);
            cmd.Parameters.AddWithValue("@p_Code", subLocation.Code);
            cmd.Parameters.AddWithValue("@p_SubLocationName", subLocation.SubLocationName);
            cmd.Parameters.AddWithValue("@p_Latitude", subLocation.Latitude ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@p_Longitude", subLocation.Longitude ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@p_Floor", subLocation.Floor ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@p_IsActive", subLocation.IsActive);
            conn.Open();
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                var message = reader["Message"].ToString();
                return message == "SubLocation updated successfully";
            }
            return false;
        }

        public bool DeleteSubLocation(int id)
        {
            using var conn = new MySqlConnection(_connStr);
            using var cmd = new MySqlCommand("USP_DeleteSubLocation", conn)
            {
                CommandType = System.Data.CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@p_ID", id);
            conn.Open();
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                var message = reader["Message"].ToString();
                return message == "SubLocation deleted successfully";
            }
            return false;
        }



        public IEnumerable<SubLocation> GetSubLocationsByLocationId(int locationId)
        {
            var list = new List<SubLocation>();
            using var conn = new MySqlConnection(_connStr);
            using var cmd = new MySqlCommand("USP_GetSubLocationsByLocationID", conn)
            {
                CommandType = System.Data.CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@p_LocationID", locationId);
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

    }
}
//Pragya