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
            using var cmd = new MySqlCommand("USP_GetAllDisposalRequests", conn)
            {
                CommandType = System.Data.CommandType.StoredProcedure
            };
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
            using var cmd = new MySqlCommand("USP_GetDisposalRequestById", conn)
            {
                CommandType = System.Data.CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@p_ID", id);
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
            using var cmd = new MySqlCommand("USP_AddDisposalRequest", conn)
            {
                CommandType = System.Data.CommandType.StoredProcedure
            };

            AddParameters(cmd, disposalRequest);
            conn.Open();
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return reader["Message"].ToString() == "Disposal request created successfully";
            }
            return false;
        }

        public bool UpdateDisposalRequest(DisposalRequest disposalRequest)
        {
            using var conn = new MySqlConnection(_connStr);
            using var cmd = new MySqlCommand("USP_UpdateDisposalRequest", conn)
            {
                CommandType = System.Data.CommandType.StoredProcedure
            };

            cmd.Parameters.AddWithValue("@p_ID", disposalRequest.ID);
            AddParameters(cmd, disposalRequest);
            conn.Open();
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return reader["Message"].ToString() == "Disposal request updated successfully";
            }
            return false;
        }

        public bool DeleteDisposalRequest(int id)
        {
            using var conn = new MySqlConnection(_connStr);
            using var cmd = new MySqlCommand("USP_DeleteDisposalRequest", conn)
            {
                CommandType = System.Data.CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@p_ID", id);
            conn.Open();
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return reader["Message"].ToString() == "Disposal request deleted successfully";
            }
            return false;
        }

        private void AddParameters(MySqlCommand cmd, DisposalRequest disposalRequest)
        {
            cmd.Parameters.AddWithValue("@p_FromLocationID", disposalRequest.FromLocationID);
            cmd.Parameters.AddWithValue("@p_FromSubLocationID", disposalRequest.FromSubLocationID ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@p_AssignedUserID", disposalRequest.AssignedUserID);
            cmd.Parameters.AddWithValue("@p_CategoryID", disposalRequest.CategoryID ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@p_DisposalType", disposalRequest.DisposalType);
            cmd.Parameters.AddWithValue("@p_DisposalDate", disposalRequest.DisposalDate);
            cmd.Parameters.AddWithValue("@p_Status", disposalRequest.Status);
            cmd.Parameters.AddWithValue("@p_ManagementApprovalFilePath", disposalRequest.ManagementApprovalFilePath ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@p_Remark", disposalRequest.Remark ?? (object)DBNull.Value);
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
//Pragya