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
            using var cmd = new MySqlCommand("SELECT * FROM `Conditions` WHERE IsActive = TRUE", conn); // Escaped
            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new Condition
                {
                    ID = Convert.ToInt32(reader["ID"]),
                    Name = reader["Name"].ToString(),
                    Description = reader["Description"].ToString(),
                    IsActive = Convert.ToBoolean(reader["IsActive"])
                });
            }
            return list;
        }

        public Condition GetConditionById(int id)
        {
            Condition condition = null;
            using var conn = new MySqlConnection(_connStr);
            using var cmd = new MySqlCommand("SELECT * FROM `Conditions` WHERE ID = @ID", conn); // Escaped
            cmd.Parameters.AddWithValue("@ID", id);
            conn.Open();
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                condition = new Condition
                {
                    ID = Convert.ToInt32(reader["ID"]),
                    Name = reader["Name"].ToString(),
                    Description = reader["Description"].ToString(),
                    IsActive = Convert.ToBoolean(reader["IsActive"])
                };
            }
            return condition;
        }

        public bool AddCondition(Condition condition)
        {
            using var conn = new MySqlConnection(_connStr);
            using var cmd = new MySqlCommand("INSERT INTO `Conditions` (Name, Description, IsActive) VALUES (@Name, @Description, @IsActive)", conn); // Escaped
            cmd.Parameters.AddWithValue("@Name", condition.Name);
            cmd.Parameters.AddWithValue("@Description", condition.Description);
            cmd.Parameters.AddWithValue("@IsActive", condition.IsActive);
            conn.Open();
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool UpdateCondition(Condition condition)
        {
            using var conn = new MySqlConnection(_connStr);
            using var cmd = new MySqlCommand("UPDATE `Conditions` SET Name = @Name, Description = @Description, IsActive = @IsActive WHERE ID = @ID", conn); // Escaped
            cmd.Parameters.AddWithValue("@Name", condition.Name);
            cmd.Parameters.AddWithValue("@Description", condition.Description);
            cmd.Parameters.AddWithValue("@IsActive", condition.IsActive);
            cmd.Parameters.AddWithValue("@ID", condition.ID);
            conn.Open();
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool DeleteCondition(int id)
        {
            using var conn = new MySqlConnection(_connStr);
            using var cmd = new MySqlCommand("UPDATE `Conditions` SET IsActive = FALSE WHERE ID = @ID", conn); // Escaped
            cmd.Parameters.AddWithValue("@ID", id);
            conn.Open();
            return cmd.ExecuteNonQuery() > 0;
        }
    }
}


//Pragya