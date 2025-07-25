using AssetManagementSystemAPIs.Entities;
using AssetManagementSystemAPIs.Interfaces;
using Microsoft.Extensions.Configuration;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;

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
            using var cmd = new MySqlCommand("SELECT * FROM MaintenanceRequest", conn);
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
            using var cmd = new MySqlCommand("SELECT * FROM MaintenanceRequest WHERE ID = @ID", conn);
            cmd.Parameters.AddWithValue("@ID", id);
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
            using var cmd = new MySqlCommand(@"INSERT INTO MaintenanceRequest 
                (FromLocationID, FromSubLocationID, AssignedUserID, CategoryID, StartDate, EndDate, Frequency, Status, ManagementApprovalFilePath, Remark) 
                VALUES 
                (@FromLocationID, @FromSubLocationID, @AssignedUserID, @CategoryID, @StartDate, @EndDate, @Frequency, @Status, @ManagementApprovalFilePath, @Remark)", conn);

            cmd.Parameters.AddWithValue("@FromLocationID", request.FromLocationID);
            cmd.Parameters.AddWithValue("@FromSubLocationID", request.FromSubLocationID ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@AssignedUserID", request.AssignedUserID);
            cmd.Parameters.AddWithValue("@CategoryID", request.CategoryID ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@StartDate", request.StartDate);
            cmd.Parameters.AddWithValue("@EndDate", request.EndDate);
            cmd.Parameters.AddWithValue("@Frequency", request.Frequency);
            cmd.Parameters.AddWithValue("@Status", request.Status);
            cmd.Parameters.AddWithValue("@ManagementApprovalFilePath", request.ManagementApprovalFilePath ?? string.Empty);
            cmd.Parameters.AddWithValue("@Remark", request.Remark ?? string.Empty);

            conn.Open();
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool UpdateMaintenanceRequest(MaintenanceRequest request)
        {
            using var conn = new MySqlConnection(_connStr);
            using var cmd = new MySqlCommand(@"UPDATE MaintenanceRequest SET 
                FromLocationID = @FromLocationID,
                FromSubLocationID = @FromSubLocationID,
                AssignedUserID = @AssignedUserID,
                CategoryID = @CategoryID,
                StartDate = @StartDate,
                EndDate = @EndDate,
                Frequency = @Frequency,
                Status = @Status,
                ManagementApprovalFilePath = @ManagementApprovalFilePath,
                Remark = @Remark
                WHERE ID = @ID", conn);

            cmd.Parameters.AddWithValue("@FromLocationID", request.FromLocationID);
            cmd.Parameters.AddWithValue("@FromSubLocationID", request.FromSubLocationID ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@AssignedUserID", request.AssignedUserID);
            cmd.Parameters.AddWithValue("@CategoryID", request.CategoryID ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@StartDate", request.StartDate);
            cmd.Parameters.AddWithValue("@EndDate", request.EndDate);
            cmd.Parameters.AddWithValue("@Frequency", request.Frequency);
            cmd.Parameters.AddWithValue("@Status", request.Status);
            cmd.Parameters.AddWithValue("@ManagementApprovalFilePath", request.ManagementApprovalFilePath ?? string.Empty);
            cmd.Parameters.AddWithValue("@Remark", request.Remark ?? string.Empty);
            cmd.Parameters.AddWithValue("@ID", request.ID);

            conn.Open();
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool DeleteMaintenanceRequest(int id)
        {
            using var conn = new MySqlConnection(_connStr);
            using var cmd = new MySqlCommand("DELETE FROM MaintenanceRequest WHERE ID = @ID", conn);
            cmd.Parameters.AddWithValue("@ID", id);
            conn.Open();
            return cmd.ExecuteNonQuery() > 0;
        }
    }
}

//pragya