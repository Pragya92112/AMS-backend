using AssetManagementSystemAPIs.Entities;
using AssetManagementSystemAPIs.Interfaces;
using Microsoft.Extensions.Configuration;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;

namespace AssetManagementSystemAPIs.Services
{
    public class PriorityService : IPriorityService
    {
        private readonly string _connStr;

        public PriorityService(IConfiguration configuration)
        {
            _connStr = configuration.GetConnectionString("MySqlConn");
        }

        public IEnumerable<Priority> GetAllPriorities()
        {
            var list = new List<Priority>();
            using var conn = new MySqlConnection(_connStr);
            using var cmd = new MySqlCommand("SELECT * FROM `Priorities` WHERE IsActive = TRUE", conn);
            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new Priority
                {
                    ID = Convert.ToInt32(reader["ID"]),
                    Title = reader["Title"].ToString(),
                    Color = reader["Color"].ToString(),
                    IsActive = Convert.ToBoolean(reader["IsActive"])
                });
            }
            return list;
        }

        public Priority GetPriorityById(int id)
        {
            Priority priority = null;
            using var conn = new MySqlConnection(_connStr);
            using var cmd = new MySqlCommand("SELECT * FROM `Priorities` WHERE ID = @ID", conn);
            cmd.Parameters.AddWithValue("@ID", id);
            conn.Open();
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                priority = new Priority
                {
                    ID = Convert.ToInt32(reader["ID"]),
                    Title = reader["Title"].ToString(),
                    Color = reader["Color"].ToString(),
                    IsActive = Convert.ToBoolean(reader["IsActive"])
                };
            }
            return priority;
        }

        public bool AddPriority(Priority priority)
        {
            using var conn = new MySqlConnection(_connStr);
            using var cmd = new MySqlCommand("INSERT INTO `Priorities` (Title, Color, IsActive) VALUES (@Title, @Color, @IsActive)", conn);
            cmd.Parameters.AddWithValue("@Title", priority.Title);
            cmd.Parameters.AddWithValue("@Color", priority.Color);
            cmd.Parameters.AddWithValue("@IsActive", priority.IsActive);
            conn.Open();
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool UpdatePriority(Priority priority)
        {
            using var conn = new MySqlConnection(_connStr);
            using var cmd = new MySqlCommand("UPDATE `Priorities` SET Title = @Title, Color = @Color, IsActive = @IsActive WHERE ID = @ID", conn);
            cmd.Parameters.AddWithValue("@Title", priority.Title);
            cmd.Parameters.AddWithValue("@Color", priority.Color);
            cmd.Parameters.AddWithValue("@IsActive", priority.IsActive);
            cmd.Parameters.AddWithValue("@ID", priority.ID);
            conn.Open();
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool DeletePriority(int id)
        {
            using var conn = new MySqlConnection(_connStr);
            using var cmd = new MySqlCommand("UPDATE `Priorities` SET IsActive = FALSE WHERE ID = @ID", conn);
            cmd.Parameters.AddWithValue("@ID", id);
            conn.Open();
            return cmd.ExecuteNonQuery() > 0;
        }
    }
}

//pragya