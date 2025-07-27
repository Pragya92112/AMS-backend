using AssetManagementSystemAPIs.Entities;
using AssetManagementSystemAPIs.Interfaces;
using Microsoft.Extensions.Configuration;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;

namespace AssetManagementSystemAPIs.Services
{
    public class OrderStatusService : IOrderStatusService
    {
        private readonly string _connStr;

        public OrderStatusService(IConfiguration configuration)
        {
            _connStr = configuration.GetConnectionString("MySqlConn");
        }

        public IEnumerable<OrderStatus> GetAllStatuses()
        {
            var list = new List<OrderStatus>();
            using var conn = new MySqlConnection(_connStr);
            using var cmd = new MySqlCommand("USP_OrderStatus_GetAll", conn)
            {
                CommandType = System.Data.CommandType.StoredProcedure
            };
            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new OrderStatus
                {
                    ID = Convert.ToInt32(reader["ID"]),
                    Name = reader["Name"].ToString(),
                    Icon = reader["Icon"]?.ToString(),
                    Color = reader["Color"]?.ToString(),
                    MailTemplateID = reader["MailTemplateID"] != DBNull.Value ? Convert.ToInt32(reader["MailTemplateID"]) : (int?)null,
                    
                    IsActive = Convert.ToBoolean(reader["IsActive"]),
                    CreatedAt = Convert.ToDateTime(reader["CreatedAt"]),
                    UpdatedAt = Convert.ToDateTime(reader["UpdatedAt"])
                });
            }
            return list;
        }

        public OrderStatus GetStatusById(int id)
        {
            OrderStatus status = null;
            using var conn = new MySqlConnection(_connStr);
            using var cmd = new MySqlCommand("USP_OrderStatus_GetById", conn)
            {
                CommandType = System.Data.CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@p_ID", id);
            conn.Open();
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                status = new OrderStatus
                {
                    ID = Convert.ToInt32(reader["ID"]),
                    Name = reader["Name"].ToString(),
                    Icon = reader["Icon"]?.ToString(),
                    Color = reader["Color"]?.ToString(),
                    MailTemplateID = reader["MailTemplateID"] != DBNull.Value ? Convert.ToInt32(reader["MailTemplateID"]) : (int?)null,
                    IsActive = Convert.ToBoolean(reader["IsActive"]),
                    CreatedAt = Convert.ToDateTime(reader["CreatedAt"]),
                    UpdatedAt = Convert.ToDateTime(reader["UpdatedAt"])
                };
            }
            return status;
        }

        public bool AddStatus(OrderStatus status)
        {
            using var conn = new MySqlConnection(_connStr);
            using var cmd = new MySqlCommand("USP_OrderStatus_Insert", conn)
            {
                CommandType = System.Data.CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@p_Name", status.Name);
            cmd.Parameters.AddWithValue("@p_Icon", status.Icon);
            cmd.Parameters.AddWithValue("@p_Color", status.Color);
            cmd.Parameters.AddWithValue("@p_MailTemplateID", status.MailTemplateID);
            cmd.Parameters.AddWithValue("@p_IsActive", status.IsActive);
            conn.Open();
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool UpdateStatus(OrderStatus status)
        {
            using var conn = new MySqlConnection(_connStr);
            using var cmd = new MySqlCommand("USP_OrderStatus_Update", conn)
            {
                CommandType = System.Data.CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@p_ID", status.ID);
            cmd.Parameters.AddWithValue("@p_Name", status.Name);
            cmd.Parameters.AddWithValue("@p_Icon", status.Icon);
            cmd.Parameters.AddWithValue("@p_Color", status.Color);
            cmd.Parameters.AddWithValue("@p_MailTemplateID", status.MailTemplateID);
            cmd.Parameters.AddWithValue("@p_IsActive", status.IsActive);
            conn.Open();
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool DeleteStatus(int id)
        {
            using var conn = new MySqlConnection(_connStr);
            using var cmd = new MySqlCommand("USP_OrderStatus_Delete", conn)
            {
                CommandType = System.Data.CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@p_ID", id);
            conn.Open();
            return cmd.ExecuteNonQuery() > 0;
        }
    }
}


//Pragya