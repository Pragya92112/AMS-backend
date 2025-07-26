using AssetManagementSystemAPIs.Entities;
using AssetManagementSystemAPIs.Interfaces;
using Microsoft.Extensions.Configuration;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;

namespace AssetManagementSystemAPIs.Services
{
    public class ConditionService : IConditionService
    {
        private readonly string _connStr;

        public ConditionService(IConfiguration configuration)
        {
            _connStr = configuration.GetConnectionString("MySqlConn");
        }

        public IEnumerable<Condition> GetAllConditions()
        {
            var list = new List<Condition>();
            using var conn = new MySqlConnection(_connStr);
            using var cmd = new MySqlCommand("USP_GetAllConditions", conn)
            {
                CommandType = System.Data.CommandType.StoredProcedure
            };
            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new Condition
                {
                    ID = Convert.ToInt32(reader["id"]),
                    Name = reader["name"].ToString(),
                    Description = reader["description"].ToString(),
                    IsActive = Convert.ToBoolean(reader["IsActive"])
                });
            }
            return list;
        }

        public Condition GetConditionById(int id)
        {
            Condition condition = null;
            using var conn = new MySqlConnection(_connStr);
            using var cmd = new MySqlCommand("USP_GetConditionById", conn)
            {
                CommandType = System.Data.CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@p_id", id);
            conn.Open();
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                condition = new Condition
                {
                    ID = Convert.ToInt32(reader["id"]),
                    Name = reader["name"].ToString(),
                    Description = reader["description"].ToString(),
                    IsActive = Convert.ToBoolean(reader["IsActive"])
                };
            }
            return condition;
        }

        public bool AddCondition(Condition condition)
        {
            using var conn = new MySqlConnection(_connStr);
            using var cmd = new MySqlCommand("USP_AddCondition", conn)
            {
                CommandType = System.Data.CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@p_name", condition.Name);
            cmd.Parameters.AddWithValue("@p_description", condition.Description);
            cmd.Parameters.AddWithValue("@p_IsActive", condition.IsActive);
            conn.Open();
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                var message = reader["Message"].ToString();
                return message == "Condition added successfully";
            }
            return false;
        }

        public bool UpdateCondition(Condition condition)
        {
            using var conn = new MySqlConnection(_connStr);
            using var cmd = new MySqlCommand("USP_UpdateCondition", conn)
            {
                CommandType = System.Data.CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@p_id", condition.ID);
            cmd.Parameters.AddWithValue("@p_name", condition.Name);
            cmd.Parameters.AddWithValue("@p_description", condition.Description);
            cmd.Parameters.AddWithValue("@p_IsActive", condition.IsActive);
            conn.Open();
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                var message = reader["Message"].ToString();
                return message == "Condition updated successfully";
            }
            return false;
        }

        public bool DeleteCondition(int id)
        {
            using var conn = new MySqlConnection(_connStr);
            using var cmd = new MySqlCommand("USP_DeleteCondition", conn)
            {
                CommandType = System.Data.CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@p_id", id);
            conn.Open();
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                var message = reader["Message"].ToString();
                return message == "Condition deleted successfully";
            }
            return false;
        }
    }
}
//Pragya