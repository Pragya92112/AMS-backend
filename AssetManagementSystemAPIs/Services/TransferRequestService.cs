using AssetManagementSystemAPIs.Entities;
using AssetManagementSystemAPIs.Interfaces;
using Microsoft.Extensions.Configuration;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;

namespace AssetManagementSystemAPIs.Services
{
    public class TransferRequestService : ITransferRequestService
    {
        private readonly string _connStr;

        public TransferRequestService(IConfiguration configuration)
        {
            _connStr = configuration.GetConnectionString("MySqlConn");
        }

        public IEnumerable<TransferRequest> GetAllTransferRequests()
        {
            var list = new List<TransferRequest>();
            using var conn = new MySqlConnection(_connStr);
            using var cmd = new MySqlCommand("SELECT * FROM TransferRequest", conn);
            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(MapToTransferRequest(reader));
            }
            return list;
        }

        public TransferRequest GetTransferRequestById(int id)
        {
            TransferRequest request = null;
            using var conn = new MySqlConnection(_connStr);
            using var cmd = new MySqlCommand("SELECT * FROM TransferRequest WHERE ID = @ID", conn);
            cmd.Parameters.AddWithValue("@ID", id);
            conn.Open();
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                request = MapToTransferRequest(reader);
            }
            return request;
        }

        public bool AddTransferRequest(TransferRequest tr)
        {
            using var conn = new MySqlConnection(_connStr);
            using var cmd = new MySqlCommand(@"INSERT INTO TransferRequest
                (FromLocationID, FromSubLocationID, ToLocationID, ToSubLocationID, 
                 AssignedUserID, ToUserID, CategoryID, TransferDate, 
                 InvoiceFilePath, ManagementApprovalFilePath, Status, Remark) 
                 VALUES 
                (@FromLocationID, @FromSubLocationID, @ToLocationID, @ToSubLocationID,
                 @AssignedUserID, @ToUserID, @CategoryID, @TransferDate, 
                 @InvoiceFilePath, @ManagementApprovalFilePath, @Status, @Remark)", conn);

            SetParameters(cmd, tr);
            conn.Open();
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool UpdateTransferRequest(TransferRequest tr)
        {
            using var conn = new MySqlConnection(_connStr);
            using var cmd = new MySqlCommand(@"UPDATE TransferRequest SET 
                FromLocationID = @FromLocationID,
                FromSubLocationID = @FromSubLocationID,
                ToLocationID = @ToLocationID,
                ToSubLocationID = @ToSubLocationID,
                AssignedUserID = @AssignedUserID,
                ToUserID = @ToUserID,
                CategoryID = @CategoryID,
                TransferDate = @TransferDate,
                InvoiceFilePath = @InvoiceFilePath,
                ManagementApprovalFilePath = @ManagementApprovalFilePath,
                Status = @Status,
                Remark = @Remark
                WHERE ID = @ID", conn);

            SetParameters(cmd, tr);
            cmd.Parameters.AddWithValue("@ID", tr.ID);
            conn.Open();
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool DeleteTransferRequest(int id)
        {
            using var conn = new MySqlConnection(_connStr);
            using var cmd = new MySqlCommand("DELETE FROM TransferRequest WHERE ID = @ID", conn);
            cmd.Parameters.AddWithValue("@ID", id);
            conn.Open();
            return cmd.ExecuteNonQuery() > 0;
        }

        // Helper to reduce repetition
        private void SetParameters(MySqlCommand cmd, TransferRequest tr)
        {
            cmd.Parameters.AddWithValue("@FromLocationID", tr.FromLocationID);
            cmd.Parameters.AddWithValue("@FromSubLocationID", (object?)tr.FromSubLocationID ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@ToLocationID", tr.ToLocationID);
            cmd.Parameters.AddWithValue("@ToSubLocationID", (object?)tr.ToSubLocationID ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@AssignedUserID", tr.AssignedUserID);
            cmd.Parameters.AddWithValue("@ToUserID", tr.ToUserID);
            cmd.Parameters.AddWithValue("@CategoryID", (object?)tr.CategoryID ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@TransferDate", tr.TransferDate);
            cmd.Parameters.AddWithValue("@InvoiceFilePath", (object?)tr.InvoiceFilePath ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@ManagementApprovalFilePath", (object?)tr.ManagementApprovalFilePath ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Status", tr.Status);
            cmd.Parameters.AddWithValue("@Remark", (object?)tr.Remark ?? DBNull.Value);
        }

        // Helper to map DB to object
        private TransferRequest MapToTransferRequest(MySqlDataReader reader)
        {
            return new TransferRequest
            {
                ID = Convert.ToInt32(reader["ID"]),
                FromLocationID = Convert.ToInt32(reader["FromLocationID"]),
                FromSubLocationID = reader["FromSubLocationID"] == DBNull.Value ? null : Convert.ToInt32(reader["FromSubLocationID"]),
                ToLocationID = Convert.ToInt32(reader["ToLocationID"]),
                ToSubLocationID = reader["ToSubLocationID"] == DBNull.Value ? null : Convert.ToInt32(reader["ToSubLocationID"]),
                AssignedUserID = Convert.ToInt32(reader["AssignedUserID"]),
                ToUserID = Convert.ToInt32(reader["ToUserID"]),
                CategoryID = reader["CategoryID"] == DBNull.Value ? null : Convert.ToInt32(reader["CategoryID"]),
                TransferDate = Convert.ToDateTime(reader["TransferDate"]),
                InvoiceFilePath = reader["InvoiceFilePath"]?.ToString(),
                ManagementApprovalFilePath = reader["ManagementApprovalFilePath"]?.ToString(),
                Status = reader["Status"].ToString(),
                Remark = reader["Remark"]?.ToString(),
                CreatedAt = Convert.ToDateTime(reader["CreatedAt"]),
                UpdatedAt = Convert.ToDateTime(reader["UpdatedAt"])
            };
        }
    }
}

//pragya