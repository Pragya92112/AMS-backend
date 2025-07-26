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
            using var cmd = new MySqlCommand("USP_GetAllTransferRequests", conn)
            {
                CommandType = System.Data.CommandType.StoredProcedure
            };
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
            using var cmd = new MySqlCommand("USP_GetTransferRequestById", conn)
            {
                CommandType = System.Data.CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("p_ID", id);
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
            using var cmd = new MySqlCommand("USP_AddTransferRequest", conn)
            {
                CommandType = System.Data.CommandType.StoredProcedure
            };
            SetParameters(cmd, tr, false);
            conn.Open();
            using var reader = cmd.ExecuteReader();
            return reader.Read() && Convert.ToInt32(reader["Success"]) == 1;
        }

        public bool UpdateTransferRequest(TransferRequest tr)
        {
            using var conn = new MySqlConnection(_connStr);
            using var cmd = new MySqlCommand("USP_UpdateTransferRequest", conn)
            {
                CommandType = System.Data.CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("p_ID", tr.ID);
            SetParameters(cmd, tr, false);
            conn.Open();
            using var reader = cmd.ExecuteReader();
            return reader.Read() && Convert.ToInt32(reader["Success"]) == 1;
        }

        public bool DeleteTransferRequest(int id)
        {
            using var conn = new MySqlConnection(_connStr);
            using var cmd = new MySqlCommand("USP_DeleteTransferRequest", conn)
            {
                CommandType = System.Data.CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("p_ID", id);
            conn.Open();
            using var reader = cmd.ExecuteReader();
            return reader.Read() && Convert.ToInt32(reader["Success"]) == 1;
        }

        private void SetParameters(MySqlCommand cmd, TransferRequest tr, bool includeId)
        {
            cmd.Parameters.AddWithValue("p_FromLocationID", tr.FromLocationID);
            cmd.Parameters.AddWithValue("p_FromSubLocationID", (object?)tr.FromSubLocationID ?? DBNull.Value);
            cmd.Parameters.AddWithValue("p_ToLocationID", tr.ToLocationID);
            cmd.Parameters.AddWithValue("p_ToSubLocationID", (object?)tr.ToSubLocationID ?? DBNull.Value);
            cmd.Parameters.AddWithValue("p_AssignedUserID", tr.AssignedUserID);
            cmd.Parameters.AddWithValue("p_ToUserID", tr.ToUserID);
            cmd.Parameters.AddWithValue("p_CategoryID", (object?)tr.CategoryID ?? DBNull.Value);
            cmd.Parameters.AddWithValue("p_TransferDate", tr.TransferDate);
            cmd.Parameters.AddWithValue("p_InvoiceFilePath", (object?)tr.InvoiceFilePath ?? DBNull.Value);
            cmd.Parameters.AddWithValue("p_ManagementApprovalFilePath", (object?)tr.ManagementApprovalFilePath ?? DBNull.Value);
            cmd.Parameters.AddWithValue("p_Status", tr.Status);
            cmd.Parameters.AddWithValue("p_Remark", (object?)tr.Remark ?? DBNull.Value);
        }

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
//Pragya