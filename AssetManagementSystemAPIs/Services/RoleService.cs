using AssetManagementSystemAPIs.Entities;
using AssetManagementSystemAPIs.Interfaces;
using Microsoft.Extensions.Configuration;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;

namespace AssetManagementSystemAPIs.Services
{
    public class RoleService : IRoleService
    {
        private readonly string _connStr;

        public RoleService(IConfiguration configuration)
        {
            _connStr = configuration.GetConnectionString("MySqlConn");
        }

        public IEnumerable<Role> GetAllRoles()
        {
            var list = new List<Role>();
            using var conn = new MySqlConnection(_connStr);
            using var cmd = new MySqlCommand("SELECT * FROM Role WHERE IsActive = TRUE", conn);
            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new Role
                {
                    ID = Convert.ToInt32(reader["ID"]),
                    RoleName = reader["RoleName"].ToString(),
                    IsActive = Convert.ToBoolean(reader["IsActive"])
                });
            }
            return list;
        }

        public Role GetRoleById(int id)
        {
            Role role = null;
            using var conn = new MySqlConnection(_connStr);
            using var cmd = new MySqlCommand("SELECT * FROM Role WHERE ID = @ID", conn);
            cmd.Parameters.AddWithValue("@ID", id);
            conn.Open();
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                role = new Role
                {
                    ID = Convert.ToInt32(reader["ID"]),
                    RoleName = reader["RoleName"].ToString(),
                    IsActive = Convert.ToBoolean(reader["IsActive"])
                };
            }
            return role;
        }

        public bool AddRole(Role role)
        {
            using var conn = new MySqlConnection(_connStr);
            using var cmd = new MySqlCommand("INSERT INTO Role (RoleName, IsActive) VALUES (@RoleName, @IsActive)", conn);
            cmd.Parameters.AddWithValue("@RoleName", role.RoleName);
            cmd.Parameters.AddWithValue("@IsActive", role.IsActive);
            conn.Open();
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool UpdateRole(Role role)
        {
            using var conn = new MySqlConnection(_connStr);
            using var cmd = new MySqlCommand("UPDATE Role SET RoleName = @RoleName, IsActive = @IsActive WHERE ID = @ID", conn);
            cmd.Parameters.AddWithValue("@RoleName", role.RoleName);
            cmd.Parameters.AddWithValue("@IsActive", role.IsActive);
            cmd.Parameters.AddWithValue("@ID", role.ID);
            conn.Open();
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool DeleteRole(int id)
        {
            using var conn = new MySqlConnection(_connStr);
            using var cmd = new MySqlCommand("UPDATE Role SET IsActive = FALSE WHERE ID = @ID", conn);
            cmd.Parameters.AddWithValue("@ID", id);
            conn.Open();
            return cmd.ExecuteNonQuery() > 0;
        }
    }
}


//Ujjwal