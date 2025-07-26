using AssetManagementSystemAPIs.Entities;
using AssetManagementSystemAPIs.Interfaces;
using Microsoft.Extensions.Configuration;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;

namespace AssetManagementSystemAPIs.Services
{
    public class TeamMemberService : ITeamMemberService
    {
        private readonly string _connStr;

        public TeamMemberService(IConfiguration configuration)
        {
            _connStr = configuration.GetConnectionString("MySqlConn");
        }

        public IEnumerable<TeamMember> GetAllUsers()
        {
            var list = new List<TeamMember>();
            using var conn = new MySqlConnection(_connStr);
            using var cmd = new MySqlCommand("USP_GetAllTeamMembers", conn)
            {
                CommandType = System.Data.CommandType.StoredProcedure
            };
            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(MapReaderToTeamMember(reader));
            }
            return list;
        }

        public TeamMember GetUserById(int id)
        {
            TeamMember user = null;
            using var conn = new MySqlConnection(_connStr);
            using var cmd = new MySqlCommand("USP_GetTeamMemberById", conn)
            {
                CommandType = System.Data.CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@p_ID", id);
            conn.Open();
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                user = MapReaderToTeamMember(reader);
            }
            return user;
        }

        public bool AddUser(TeamMember user)
        {
            using var conn = new MySqlConnection(_connStr);
            using var cmd = new MySqlCommand("USP_AddTeamMember", conn)
            {
                CommandType = System.Data.CommandType.StoredProcedure
            };

            cmd.Parameters.AddWithValue("@p_FirstName", user.FirstName);
            cmd.Parameters.AddWithValue("@p_LastName", user.LastName);
            cmd.Parameters.AddWithValue("@p_Email", user.Email);
            cmd.Parameters.AddWithValue("@p_PasswordHash", user.PasswordHash);
            cmd.Parameters.AddWithValue("@p_EmployeeCode", user.EmployeeCode);
            cmd.Parameters.AddWithValue("@p_Mobile", user.Mobile);
            cmd.Parameters.AddWithValue("@p_RoleID", user.RoleID);
            cmd.Parameters.AddWithValue("@p_Bio", user.Bio ?? string.Empty);

            conn.Open();
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool UpdateUser(TeamMember user)
        {
            using var conn = new MySqlConnection(_connStr);
            using var cmd = new MySqlCommand("USP_UpdateTeamMember", conn)
            {
                CommandType = System.Data.CommandType.StoredProcedure
            };

            cmd.Parameters.AddWithValue("@p_ID", user.ID);
            cmd.Parameters.AddWithValue("@p_FirstName", user.FirstName);
            cmd.Parameters.AddWithValue("@p_LastName", user.LastName);
            cmd.Parameters.AddWithValue("@p_Email", user.Email);
            cmd.Parameters.AddWithValue("@p_PasswordHash", user.PasswordHash);
            cmd.Parameters.AddWithValue("@p_EmployeeCode", user.EmployeeCode);
            cmd.Parameters.AddWithValue("@p_Mobile", user.Mobile);
            cmd.Parameters.AddWithValue("@p_RoleID", user.RoleID);
            cmd.Parameters.AddWithValue("@p_Bio", user.Bio ?? string.Empty);
            cmd.Parameters.AddWithValue("@p_IsActive", user.IsActive);

            conn.Open();
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool DeleteUser(int id)
        {
            using var conn = new MySqlConnection(_connStr);
            using var cmd = new MySqlCommand("USP_DeleteTeamMember", conn)
            {
                CommandType = System.Data.CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@p_ID", id);
            conn.Open();
            return cmd.ExecuteNonQuery() > 0;
        }

        private TeamMember MapReaderToTeamMember(MySqlDataReader reader)
        {
            return new TeamMember
            {
                ID = Convert.ToInt32(reader["ID"]),
                FirstName = reader["FirstName"]?.ToString(),
                LastName = reader["LastName"]?.ToString(),
                Email = reader["Email"]?.ToString(),
                PasswordHash = reader["PasswordHash"]?.ToString(),
                EmployeeCode = reader["EmployeeCode"]?.ToString(),
                Mobile = reader["Mobile"]?.ToString(),
                RoleID = Convert.ToInt32(reader["RoleID"]),
                Bio = reader["Bio"]?.ToString(),
                IsActive = Convert.ToBoolean(reader["IsActive"]),
                CreatedAt = Convert.ToDateTime(reader["CreatedAt"]),
                UpdatedAt = Convert.ToDateTime(reader["UpdatedAt"])
            };
        }
    }
}
//Ujjwal