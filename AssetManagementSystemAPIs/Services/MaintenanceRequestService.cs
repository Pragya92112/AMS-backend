using AssetManagementSystemAPIs.Entities;
using AssetManagementSystemAPIs.Interfaces;
using Microsoft.Extensions.Configuration;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;

namespace AssetManagementSystemAPIs.Services
{
    public class MaintenanceRequestService : IMaintenanceRequestService
    {
        private readonly string _connStr;

        public MaintenanceRequestService(IConfiguration configuration)
        {
            _connStr = configuration.GetConnectionString("MySqlConn");
        }

        public IEnumerable<MaintenanceRequest> GetAllMaintenanceRequests()
        {
            var list = new List<MaintenanceRequest>();
            using var conn = new MySqlConnection(_connStr);
            using var cmd = new MySqlCommand("USP_GetAllMaintenanceRequests", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new MaintenanceRequest
                {
                    ID = Convert.ToInt32(reader["ID"]),
                    FromLocationID = Convert.ToInt32(reader["FromLocationID"]),
                    FromSubLocationID = reader["FromSubLocationID"] == DBNull.Value ? null : Convert.ToInt32(reader["FromSubLocationID"]),
                    AssignedUserID = Convert.ToInt32(reader["AssignedUserID"]),
                    CategoryID = reader["CategoryID"] == DBNull.Value ? null : Convert.ToInt32(reader["CategoryID"]),
                    StartDate = Convert.ToDateTime(reader["StartDate"]),
                    EndDate = Convert.ToDateTime(reader["EndDate"]),
                    Frequency = reader["Frequency"].ToString(),
                    Status = reader["Status"].ToString(),
                    ManagementApprovalFilePath = reader["ManagementApprovalFilePath"].ToString(),
                    Remark = reader["Remark"].ToString(),
                    CreatedAt = Convert.ToDateTime(reader["CreatedAt"]),
                    UpdatedAt = Convert.ToDateTime(reader["UpdatedAt"])
                });
            }
            return list;
        }

        public MaintenanceRequest GetMaintenanceRequestById(int id)
        {
            MaintenanceRequest request = null;
            using var conn = new MySqlConnection(_connStr);
            using var cmd = new MySqlCommand("USP_GetMaintenanceRequestById", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@p_ID", id);
            conn.Open();
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                request = new MaintenanceRequest
                {
                    ID = Convert.ToInt32(reader["ID"]),
                    FromLocationID = Convert.ToInt32(reader["FromLocationID"]),
                    FromSubLocationID = reader["FromSubLocationID"] == DBNull.Value ? null : Convert.ToInt32(reader["FromSubLocationID"]),
                    AssignedUserID = Convert.ToInt32(reader["AssignedUserID"]),
                    CategoryID = reader["CategoryID"] == DBNull.Value ? null : Convert.ToInt32(reader["CategoryID"]),
                    StartDate = Convert.ToDateTime(reader["StartDate"]),
                    EndDate = Convert.ToDateTime(reader["EndDate"]),
                    Frequency = reader["Frequency"].ToString(),
                    Status = reader["Status"].ToString(),
                    ManagementApprovalFilePath = reader["ManagementApprovalFilePath"].ToString(),
                    Remark = reader["Remark"].ToString(),
                    CreatedAt = Convert.ToDateTime(reader["CreatedAt"]),
                    UpdatedAt = Convert.ToDateTime(reader["UpdatedAt"])
                };
            }
            return request;
        }

        public bool AddMaintenanceRequest(MaintenanceRequest request)
        {
            using var conn = new MySqlConnection(_connStr);
            using var cmd = new MySqlCommand("USP_AddMaintenanceRequest", conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.AddWithValue("@p_FromLocationID", request.FromLocationID);
            cmd.Parameters.AddWithValue("@p_FromSubLocationID", request.FromSubLocationID ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@p_AssignedUserID", request.AssignedUserID);
            cmd.Parameters.AddWithValue("@p_CategoryID", request.CategoryID ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@p_StartDate", request.StartDate);
            cmd.Parameters.AddWithValue("@p_EndDate", request.EndDate);
            cmd.Parameters.AddWithValue("@p_Frequency", request.Frequency);
            cmd.Parameters.AddWithValue("@p_Status", request.Status);
            cmd.Parameters.AddWithValue("@p_ManagementApprovalFilePath", request.ManagementApprovalFilePath ?? string.Empty);
            cmd.Parameters.AddWithValue("@p_Remark", request.Remark ?? string.Empty);

            conn.Open();
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool UpdateMaintenanceRequest(MaintenanceRequest request)
        {
            using var conn = new MySqlConnection(_connStr);
            using var cmd = new MySqlCommand("USP_UpdateMaintenanceRequest", conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.AddWithValue("@p_ID", request.ID);
            cmd.Parameters.AddWithValue("@p_FromLocationID", request.FromLocationID);
            cmd.Parameters.AddWithValue("@p_FromSubLocationID", request.FromSubLocationID ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@p_AssignedUserID", request.AssignedUserID);
            cmd.Parameters.AddWithValue("@p_CategoryID", request.CategoryID ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@p_StartDate", request.StartDate);
            cmd.Parameters.AddWithValue("@p_EndDate", request.EndDate);
            cmd.Parameters.AddWithValue("@p_Frequency", request.Frequency);
            cmd.Parameters.AddWithValue("@p_Status", request.Status);
            cmd.Parameters.AddWithValue("@p_ManagementApprovalFilePath", request.ManagementApprovalFilePath ?? string.Empty);
            cmd.Parameters.AddWithValue("@p_Remark", request.Remark ?? string.Empty);

            conn.Open();
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool DeleteMaintenanceRequest(int id)
        {
            using var conn = new MySqlConnection(_connStr);
            using var cmd = new MySqlCommand("USP_DeleteMaintenanceRequest", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@p_ID", id);
            conn.Open();
            return cmd.ExecuteNonQuery() > 0;
        }
    }
}
//Pragya