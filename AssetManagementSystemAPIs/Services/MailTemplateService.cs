using AssetManagementSystemAPIs.Entities;
using AssetManagementSystemAPIs.Interfaces;
using Microsoft.Extensions.Configuration;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;

namespace AssetManagementSystemAPIs.Services
{
    public class MailTemplateService : IMailTemplateService
    {
        private readonly string _connStr;

        public MailTemplateService(IConfiguration configuration)
        {
            _connStr = configuration.GetConnectionString("MySqlConn");
        }

        public IEnumerable<MailTemplate> GetAllTemplates()
        {
            var templates = new List<MailTemplate>();
            using var conn = new MySqlConnection(_connStr);
            using var cmd = new MySqlCommand("USP_MailTemplate_GetAll", conn)
            {
                CommandType = System.Data.CommandType.StoredProcedure
            };
            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                templates.Add(new MailTemplate
                {
                    ID = Convert.ToInt32(reader["ID"]),
                    Title = reader["Title"].ToString(),
                    Description = reader["Description"].ToString(),
                    IsActive = Convert.ToBoolean(reader["IsActive"]),
                    CreatedAt = Convert.ToDateTime(reader["CreatedAt"]),
                    UpdatedAt = Convert.ToDateTime(reader["UpdatedAt"])
                });
            }
            return templates;
        }

        public MailTemplate GetTemplateById(int id)
        {
            MailTemplate template = null;
            using var conn = new MySqlConnection(_connStr);
            using var cmd = new MySqlCommand("USP_MailTemplate_GetById", conn)
            {
                CommandType = System.Data.CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@p_ID", id);
            conn.Open();
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                template = new MailTemplate
                {
                    ID = Convert.ToInt32(reader["ID"]),
                    Title = reader["Title"].ToString(),
                    Description = reader["Description"].ToString(),
                    IsActive = Convert.ToBoolean(reader["IsActive"]),
                    CreatedAt = Convert.ToDateTime(reader["CreatedAt"]),
                    UpdatedAt = Convert.ToDateTime(reader["UpdatedAt"])
                };
            }
            return template;
        }

        public bool AddTemplate(MailTemplate template)
        {
            using var conn = new MySqlConnection(_connStr);
            using var cmd = new MySqlCommand("USP_MailTemplate_Insert", conn)
            {
                CommandType = System.Data.CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@p_Title", template.Title);
            cmd.Parameters.AddWithValue("@p_Description", template.Description);
            cmd.Parameters.AddWithValue("@p_IsActive", template.IsActive);
            conn.Open();
            int result = cmd.ExecuteNonQuery();
            return result > 0;
        }

        public bool UpdateTemplate(MailTemplate template)
        {
            using var conn = new MySqlConnection(_connStr);
            using var cmd = new MySqlCommand("USP_MailTemplate_Update", conn)
            {
                CommandType = System.Data.CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@p_ID", template.ID);
            cmd.Parameters.AddWithValue("@p_Title", template.Title);
            cmd.Parameters.AddWithValue("@p_Description", template.Description);
            cmd.Parameters.AddWithValue("@p_IsActive", template.IsActive);
            conn.Open();
            int result = cmd.ExecuteNonQuery();
            return result > 0;
        }

        public bool DeleteTemplate(int id)
        {
            using var conn = new MySqlConnection(_connStr);
            using var cmd = new MySqlCommand("USP_MailTemplate_Delete", conn)
            {
                CommandType = System.Data.CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@p_ID", id);
            conn.Open();
            int result = cmd.ExecuteNonQuery();
            return result > 0;
        }
    }
}

//Pragya