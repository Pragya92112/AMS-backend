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
            using var cmd = new MySqlCommand("USP_Priorities_GetAll", conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;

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
            using var cmd = new MySqlCommand("USP_Priorities_GetById", conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@p_ID", id);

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
            using var cmd = new MySqlCommand("USP_Priorities_Insert", conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@p_Title", priority.Title);
            cmd.Parameters.AddWithValue("@p_Color", priority.Color);
            cmd.Parameters.AddWithValue("@p_IsActive", priority.IsActive);

            conn.Open();
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool UpdatePriority(Priority priority)
        {
            using var conn = new MySqlConnection(_connStr);
            using var cmd = new MySqlCommand("USP_Priorities_Update", conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@p_ID", priority.ID);
            cmd.Parameters.AddWithValue("@p_Title", priority.Title);
            cmd.Parameters.AddWithValue("@p_Color", priority.Color);
            cmd.Parameters.AddWithValue("@p_IsActive", priority.IsActive);

            conn.Open();
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool DeletePriority(int id)
        {
            using var conn = new MySqlConnection(_connStr);
            using var cmd = new MySqlCommand("USP_Priorities_Delete", conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@p_ID", id);

            conn.Open();
            return cmd.ExecuteNonQuery() > 0;
        }
    }
}
//Pragya