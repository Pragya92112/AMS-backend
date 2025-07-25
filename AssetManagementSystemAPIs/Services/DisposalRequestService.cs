using AssetManagementSystemAPIs.Entities;
using AssetManagementSystemAPIs.Interfaces;
using Microsoft.Extensions.Configuration;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;

namespace AssetManagementSystemAPIs.Services
{
    public class DisposalRequestService : IDisposalRequestService
    {
        private readonly string _connStr;

        public DisposalRequestService(IConfiguration configuration)
        {
            _connStr = configuration.GetConnectionString("MySqlConn");
        }

        public IEnumerable<DisposalRequest> GetAllDisposalRequests()
        {
            var list = new List<DisposalRequest>();
            using var conn = new MySqlConnection(_connStr);
            using var cmd = new MySqlCommand("SELECT * FROM DisposalRequest", conn);
            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(ReadDisposalRequest(reader));
            }
            return list;
        }

        public DisposalRequest GetDisposalRequestById(int id)
        {
            DisposalRequest request = null;
            using var conn = new MySqlConnection(_connStr);
            using var cmd = new MySqlCommand("SELECT * FROM DisposalRequest WHERE ID = @ID", conn);
            cmd.Parameters.AddWithValue("@ID", id);
            conn.Open();
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                request = ReadDisposalRequest(reader);
            }
            return request;
        }

        public bool AddDisposalRequest(DisposalRequest disposalRequest)
        {
            using var conn = new MySqlConnection(_connStr);
            using var cmd = new MySqlCommand(@"
                INSERT INTO DisposalRequest 
                (FromLocationID, FromSubLocationID, AssignedUserID, CategoryID, DisposalType, 
                 DisposalDate, Status, ManagementApprovalFilePath, Remark) 
                VALUES 
                (@FromLocationID, @FromSubLocationID, @AssignedUserID, @CategoryID, @DisposalType, 
                 @DisposalDate, @Status, @ManagementApprovalFilePath, @Remark)", conn);

            cmd.Parameters.AddWithValue("@FromLocationID", disposalRequest.FromLocationID);
            cmd.Parameters.AddWithValue("@FromSubLocationID", disposalRequest.FromSubLocationID ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@AssignedUserID", disposalRequest.AssignedUserID);
            cmd.Parameters.AddWithValue("@CategoryID", disposalRequest.CategoryID ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@DisposalType", disposalRequest.DisposalType);
            cmd.Parameters.AddWithValue("@DisposalDate", disposalRequest.DisposalDate);
            cmd.Parameters.AddWithValue("@Status", disposalRequest.Status);
            cmd.Parameters.AddWithValue("@ManagementApprovalFilePath", disposalRequest.ManagementApprovalFilePath ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@Remark", disposalRequest.Remark ?? (object)DBNull.Value);

            conn.Open();
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool UpdateDisposalRequest(DisposalRequest disposalRequest)
        {
            using var conn = new MySqlConnection(_connStr);
            using var cmd = new MySqlCommand(@"
                UPDATE DisposalRequest SET 
                    FromLocationID = @FromLocationID,
                    FromSubLocationID = @FromSubLocationID,
                    AssignedUserID = @AssignedUserID,
                    CategoryID = @CategoryID,
                    DisposalType = @DisposalType,
                    DisposalDate = @DisposalDate,
                    Status = @Status,
                    ManagementApprovalFilePath = @ManagementApprovalFilePath,
                    Remark = @Remark,
                    UpdatedAt = CURRENT_TIMESTAMP
                WHERE ID = @ID", conn);

            cmd.Parameters.AddWithValue("@FromLocationID", disposalRequest.FromLocationID);
            cmd.Parameters.AddWithValue("@FromSubLocationID", disposalRequest.FromSubLocationID ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@AssignedUserID", disposalRequest.AssignedUserID);
            cmd.Parameters.AddWithValue("@CategoryID", disposalRequest.CategoryID ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@DisposalType", disposalRequest.DisposalType);
            cmd.Parameters.AddWithValue("@DisposalDate", disposalRequest.DisposalDate);
            cmd.Parameters.AddWithValue("@Status", disposalRequest.Status);
            cmd.Parameters.AddWithValue("@ManagementApprovalFilePath", disposalRequest.ManagementApprovalFilePath ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@Remark", disposalRequest.Remark ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@ID", disposalRequest.ID);

            conn.Open();
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool DeleteDisposalRequest(int id)
        {
            using var conn = new MySqlConnection(_connStr);
            using var cmd = new MySqlCommand("DELETE FROM DisposalRequest WHERE ID = @ID", conn);
            cmd.Parameters.AddWithValue("@ID", id);
            conn.Open();
            return cmd.ExecuteNonQuery() > 0;
        }

        private DisposalRequest ReadDisposalRequest(MySqlDataReader reader)
        {
            return new DisposalRequest
            {
                ID = Convert.ToInt32(reader["ID"]),
                FromLocationID = Convert.ToInt32(reader["FromLocationID"]),
                FromSubLocationID = reader["FromSubLocationID"] == DBNull.Value ? null : Convert.ToInt32(reader["FromSubLocationID"]),
                AssignedUserID = Convert.ToInt32(reader["AssignedUserID"]),
                CategoryID = reader["CategoryID"] == DBNull.Value ? null : Convert.ToInt32(reader["CategoryID"]),
                DisposalType = reader["DisposalType"].ToString(),
                DisposalDate = Convert.ToDateTime(reader["DisposalDate"]),
                Status = reader["Status"].ToString(),
                ManagementApprovalFilePath = reader["ManagementApprovalFilePath"]?.ToString(),
                Remark = reader["Remark"]?.ToString(),
                CreatedAt = Convert.ToDateTime(reader["CreatedAt"]),
                UpdatedAt = Convert.ToDateTime(reader["UpdatedAt"])
            };
        }
    }
}

//pragya