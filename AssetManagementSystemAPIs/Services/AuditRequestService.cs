using AssetManagementSystemAPIs.Entities;
using AssetManagementSystemAPIs.Interfaces;
using Microsoft.Extensions.Configuration;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;

namespace AssetManagementSystemAPIs.Services
{
    public class AuditRequestService : IAuditRequestService
    {
        private readonly string _connStr;

        public AuditRequestService(IConfiguration configuration)
        {
            _connStr = configuration.GetConnectionString("MySqlConn");
        }

        public IEnumerable<AuditRequest> GetAllAuditRequests()
        {
            var list = new List<AuditRequest>();
            using var conn = new MySqlConnection(_connStr);
            using var cmd = new MySqlCommand("USP_GetAllAuditRequests", conn)
            {
                CommandType = System.Data.CommandType.StoredProcedure
            };
            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new AuditRequest
                {
                    ID = Convert.ToInt32(reader["ID"]),
                    AuditName = reader["AuditName"].ToString(),
                    LocationID = Convert.ToInt32(reader["LocationID"]),
                    SubLocationID = reader["SubLocationID"] != DBNull.Value ? Convert.ToInt32(reader["SubLocationID"]) : (int?)null,
                    AssignedUserID = Convert.ToInt32(reader["AssignedUserID"]),
                    ContactUserID = Convert.ToInt32(reader["ContactUserID"]),
                    CategoryID = reader["CategoryID"] != DBNull.Value ? Convert.ToInt32(reader["CategoryID"]) : (int?)null,
                    RoleID = Convert.ToInt32(reader["RoleID"]),
                    StartDate = Convert.ToDateTime(reader["StartDate"]),
                    EndDate = Convert.ToDateTime(reader["EndDate"]),
                    Remark = reader["Remark"]?.ToString(),
                    IsActive = Convert.ToBoolean(reader["IsActive"]),
                    IsDeleted = Convert.ToBoolean(reader["IsDeleted"]),
                    CreatedAt = Convert.ToDateTime(reader["CreatedAt"]),
                    UpdatedAt = Convert.ToDateTime(reader["UpdatedAt"])
                });
            }
            return list;
        }

        public AuditRequest GetAuditRequestById(int id)
        {
            AuditRequest request = null;
            using var conn = new MySqlConnection(_connStr);
            using var cmd = new MySqlCommand("USP_GetAuditRequestById", conn)
            {
                CommandType = System.Data.CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@p_ID", id);
            conn.Open();
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                request = new AuditRequest
                {
                    ID = Convert.ToInt32(reader["ID"]),
                    AuditName = reader["AuditName"].ToString(),
                    LocationID = Convert.ToInt32(reader["LocationID"]),
                    SubLocationID = reader["SubLocationID"] != DBNull.Value ? Convert.ToInt32(reader["SubLocationID"]) : (int?)null,
                    AssignedUserID = Convert.ToInt32(reader["AssignedUserID"]),
                    ContactUserID = Convert.ToInt32(reader["ContactUserID"]),
                    CategoryID = reader["CategoryID"] != DBNull.Value ? Convert.ToInt32(reader["CategoryID"]) : (int?)null,
                    RoleID = Convert.ToInt32(reader["RoleID"]),
                    StartDate = Convert.ToDateTime(reader["StartDate"]),
                    EndDate = Convert.ToDateTime(reader["EndDate"]),
                    Remark = reader["Remark"]?.ToString(),
                    IsActive = Convert.ToBoolean(reader["IsActive"]),
                    IsDeleted = Convert.ToBoolean(reader["IsDeleted"]),
                    CreatedAt = Convert.ToDateTime(reader["CreatedAt"]),
                    UpdatedAt = Convert.ToDateTime(reader["UpdatedAt"])
                };
            }
            return request;
        }

        public bool AddAuditRequest(AuditRequest request)
        {
            using var conn = new MySqlConnection(_connStr);
            using var cmd = new MySqlCommand("USP_AddAuditRequest", conn)
            {
                CommandType = System.Data.CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@p_AuditName", request.AuditName);
            cmd.Parameters.AddWithValue("@p_LocationID", request.LocationID);
            cmd.Parameters.AddWithValue("@p_SubLocationID", request.SubLocationID);
            cmd.Parameters.AddWithValue("@p_AssignedUserID", request.AssignedUserID);
            cmd.Parameters.AddWithValue("@p_ContactUserID", request.ContactUserID);
            cmd.Parameters.AddWithValue("@p_CategoryID", request.CategoryID);
            cmd.Parameters.AddWithValue("@p_RoleID", request.RoleID);
            cmd.Parameters.AddWithValue("@p_StartDate", request.StartDate);
            cmd.Parameters.AddWithValue("@p_EndDate", request.EndDate);
            cmd.Parameters.AddWithValue("@p_Remark", request.Remark);
            conn.Open();
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                var message = reader["Message"].ToString();
                return message == "Audit Request added successfully";
            }
            return false;
        }

        public bool UpdateAuditRequest(AuditRequest request)
        {
            using var conn = new MySqlConnection(_connStr);
            using var cmd = new MySqlCommand("USP_UpdateAuditRequest", conn)
            {
                CommandType = System.Data.CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@p_ID", request.ID);
            cmd.Parameters.AddWithValue("@p_AuditName", request.AuditName);
            cmd.Parameters.AddWithValue("@p_LocationID", request.LocationID);
            cmd.Parameters.AddWithValue("@p_SubLocationID", request.SubLocationID);
            cmd.Parameters.AddWithValue("@p_AssignedUserID", request.AssignedUserID);
            cmd.Parameters.AddWithValue("@p_ContactUserID", request.ContactUserID);
            cmd.Parameters.AddWithValue("@p_CategoryID", request.CategoryID);
            cmd.Parameters.AddWithValue("@p_RoleID", request.RoleID);
            cmd.Parameters.AddWithValue("@p_StartDate", request.StartDate);
            cmd.Parameters.AddWithValue("@p_EndDate", request.EndDate);
            cmd.Parameters.AddWithValue("@p_Remark", request.Remark);
            conn.Open();
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                var message = reader["Message"].ToString();
                return message == "Audit Request updated successfully";
            }
            return false;
        }

        public bool DeleteAuditRequest(int id)
        {
            using var conn = new MySqlConnection(_connStr);
            using var cmd = new MySqlCommand("USP_DeleteAuditRequest", conn)
            {
                CommandType = System.Data.CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@p_ID", id);
            conn.Open();
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                var message = reader["Message"].ToString();
                return message == "Audit Request deleted successfully";
            }
            return false;
        }
    }
}

//Pragya