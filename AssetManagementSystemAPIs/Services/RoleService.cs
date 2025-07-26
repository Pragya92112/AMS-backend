using AssetManagementSystemAPIs.Entities;
using AssetManagementSystemAPIs.Interfaces;
using Microsoft.Extensions.Configuration;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;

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
            using var cmd = new MySqlCommand("USP_GetAllRoles", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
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
            using var cmd = new MySqlCommand("USP_GetRoleById", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@p_ID", id);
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
            using var cmd = new MySqlCommand("USP_AddRole", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@p_RoleName", role.RoleName);
            cmd.Parameters.AddWithValue("@p_IsActive", role.IsActive);
            conn.Open();
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                var message = reader["Message"].ToString();
                return message == "Role added successfully";
            }
            return false;
        }

        public bool UpdateRole(Role role)
        {
            using var conn = new MySqlConnection(_connStr);
            using var cmd = new MySqlCommand("USP_UpdateRole", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@p_ID", role.ID);
            cmd.Parameters.AddWithValue("@p_RoleName", role.RoleName);
            cmd.Parameters.AddWithValue("@p_IsActive", role.IsActive);
            conn.Open();
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                var message = reader["Message"].ToString();
                return message == "Role updated successfully";
            }
            return false;
        }

        public bool DeleteRole(int id)
        {
            using var conn = new MySqlConnection(_connStr);
            using var cmd = new MySqlCommand("USP_DeleteRole", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@p_ID", id);
            conn.Open();
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                var message = reader["Message"].ToString();
                return message == "Role deleted successfully";
            }
            return false;
        }

    }
}


//Ujjwal