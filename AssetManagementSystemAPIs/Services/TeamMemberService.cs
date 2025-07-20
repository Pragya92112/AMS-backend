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
            using var cmd = new MySqlCommand("SELECT * FROM TeamMember", conn);
            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new TeamMember
                {
                    ID = Convert.ToInt32(reader["ID"]),
                    FirstName = reader["FirstName"].ToString(),
                    LastName = reader["LastName"].ToString(),
                    Email = reader["Email"].ToString(),
                    PasswordHash = reader["PasswordHash"].ToString(),
                    EmployeeCode = reader["EmployeeCode"].ToString(),
                    Mobile = reader["Mobile"].ToString(),
                    RoleID = Convert.ToInt32(reader["RoleID"]),
                    Bio = reader["Bio"].ToString(),
                    IsActive = Convert.ToBoolean(reader["IsActive"]),
                    CreatedAt = Convert.ToDateTime(reader["CreatedAt"]),
                    UpdatedAt = Convert.ToDateTime(reader["UpdatedAt"])
                });
            }
            return list;
        }

        public TeamMember GetUserById(int id)
        {
            TeamMember user = null;
            using var conn = new MySqlConnection(_connStr);
            using var cmd = new MySqlCommand("SELECT * FROM TeamMember WHERE ID = @ID", conn);
            cmd.Parameters.AddWithValue("@ID", id);
            conn.Open();
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                user = new TeamMember
                {
                    ID = Convert.ToInt32(reader["ID"]),
                    FirstName = reader["FirstName"].ToString(),
                    LastName = reader["LastName"].ToString(),
                    Email = reader["Email"].ToString(),
                    PasswordHash = reader["PasswordHash"].ToString(),
                    EmployeeCode = reader["EmployeeCode"].ToString(),
                    Mobile = reader["Mobile"].ToString(),
                    RoleID = Convert.ToInt32(reader["RoleID"]),
                    Bio = reader["Bio"].ToString(),
                    IsActive = Convert.ToBoolean(reader["IsActive"]),
                    CreatedAt = Convert.ToDateTime(reader["CreatedAt"]),
                    UpdatedAt = Convert.ToDateTime(reader["UpdatedAt"])
                };
            }
            return user;
        }

        public bool AddUser(TeamMember user)
        {
            using var conn = new MySqlConnection(_connStr);
            using var cmd = new MySqlCommand(@"
                INSERT INTO TeamMember 
                (FirstName, LastName, Email, PasswordHash, EmployeeCode, Mobile, RoleID, Bio, IsActive) 
                VALUES 
                (@FirstName, @LastName, @Email, @PasswordHash, @EmployeeCode, @Mobile, @RoleID, @Bio, @IsActive)
            ", conn);

            cmd.Parameters.AddWithValue("@FirstName", user.FirstName);
            cmd.Parameters.AddWithValue("@LastName", user.LastName);
            cmd.Parameters.AddWithValue("@Email", user.Email);
            cmd.Parameters.AddWithValue("@PasswordHash", user.PasswordHash);
            cmd.Parameters.AddWithValue("@EmployeeCode", user.EmployeeCode);
            cmd.Parameters.AddWithValue("@Mobile", user.Mobile);
            cmd.Parameters.AddWithValue("@RoleID", user.RoleID);
            cmd.Parameters.AddWithValue("@Bio", user.Bio);
            cmd.Parameters.AddWithValue("@IsActive", user.IsActive);

            conn.Open();
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool UpdateUser(TeamMember user)
        {
            using var conn = new MySqlConnection(_connStr);
            using var cmd = new MySqlCommand(@"
                UPDATE TeamMember 
                SET FirstName = @FirstName, LastName = @LastName, Email = @Email, PasswordHash = @PasswordHash,
                    EmployeeCode = @EmployeeCode, Mobile = @Mobile, RoleID = @RoleID, Bio = @Bio, IsActive = @IsActive
                WHERE ID = @ID
            ", conn);

            cmd.Parameters.AddWithValue("@FirstName", user.FirstName);
            cmd.Parameters.AddWithValue("@LastName", user.LastName);
            cmd.Parameters.AddWithValue("@Email", user.Email);
            cmd.Parameters.AddWithValue("@PasswordHash", user.PasswordHash);
            cmd.Parameters.AddWithValue("@EmployeeCode", user.EmployeeCode);
            cmd.Parameters.AddWithValue("@Mobile", user.Mobile);
            cmd.Parameters.AddWithValue("@RoleID", user.RoleID);
            cmd.Parameters.AddWithValue("@Bio", user.Bio);
            cmd.Parameters.AddWithValue("@IsActive", user.IsActive);
            cmd.Parameters.AddWithValue("@ID", user.ID);

            conn.Open();
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool DeleteUser(int id)
        {
            using var conn = new MySqlConnection(_connStr);
            using var cmd = new MySqlCommand("DELETE FROM TeamMember WHERE ID = @ID", conn);
            cmd.Parameters.AddWithValue("@ID", id);
            conn.Open();
            return cmd.ExecuteNonQuery() > 0;
        }
    }
}
//Ujjwal