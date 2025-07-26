using AssetManagementSystemAPIs.Entities;
using AssetManagementSystemAPIs.Interfaces;
using Microsoft.Extensions.Configuration;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;

namespace AssetManagementSystemAPIs.Services
{
    public class AssetCategoryService : IAssetCategoryService
    {
        private readonly string _connStr;

        public AssetCategoryService(IConfiguration configuration)
        {
            _connStr = configuration.GetConnectionString("MySqlConn");
        }

        public IEnumerable<AssetCategory> GetAllCategories()
        {
            var list = new List<AssetCategory>();
            using var conn = new MySqlConnection(_connStr);
            using var cmd = new MySqlCommand("USP_GetAllAssetCategories", conn)
            {
                CommandType = System.Data.CommandType.StoredProcedure
            };
            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new AssetCategory
                {
                    ID = Convert.ToInt32(reader["ID"]),
                    Name = reader["Name"].ToString(),
                    CategoryCode = reader["CategoryCode"].ToString(),
                    Description = reader["Description"].ToString(),
                    Status = Convert.ToBoolean(reader["Status"])
                });
            }
            return list;
        }

        public AssetCategory GetCategoryById(int id)
        {
            AssetCategory category = null;
            using var conn = new MySqlConnection(_connStr);
            using var cmd = new MySqlCommand("USP_GetAssetCategoryById", conn)
            {
                CommandType = System.Data.CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@p_ID", id);
            conn.Open();
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                category = new AssetCategory
                {
                    ID = Convert.ToInt32(reader["ID"]),
                    Name = reader["Name"].ToString(),
                    CategoryCode = reader["CategoryCode"].ToString(),
                    Description = reader["Description"].ToString(),
                    Status = Convert.ToBoolean(reader["Status"])
                };
            }
            return category;
        }

        public bool AddCategory(AssetCategory category)
        {
            using var conn = new MySqlConnection(_connStr);
            using var cmd = new MySqlCommand("USP_AddAssetCategory", conn)
            {
                CommandType = System.Data.CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@p_Name", category.Name);
            cmd.Parameters.AddWithValue("@p_CategoryCode", category.CategoryCode);
            cmd.Parameters.AddWithValue("@p_Description", category.Description);
            cmd.Parameters.AddWithValue("@p_Status", category.Status);
            conn.Open();
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                var message = reader["Message"].ToString();
                return message == "Asset Category added successfully";
            }
            return false;
        }

        public bool UpdateCategory(AssetCategory category)
        {
            using var conn = new MySqlConnection(_connStr);
            using var cmd = new MySqlCommand("USP_UpdateAssetCategory", conn)
            {
                CommandType = System.Data.CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@p_ID", category.ID);
            cmd.Parameters.AddWithValue("@p_Name", category.Name);
            cmd.Parameters.AddWithValue("@p_CategoryCode", category.CategoryCode);
            cmd.Parameters.AddWithValue("@p_Description", category.Description);
            cmd.Parameters.AddWithValue("@p_Status", category.Status);
            conn.Open();
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                var message = reader["Message"].ToString();
                return message == "Asset Category updated successfully";
            }
            return false;
        }

        public bool DeleteCategory(int id)
        {
            using var conn = new MySqlConnection(_connStr);
            using var cmd = new MySqlCommand("USP_DeleteAssetCategory", conn)
            {
                CommandType = System.Data.CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@p_ID", id);
            conn.Open();
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                var message = reader["Message"].ToString();
                return message == "Asset Category deleted successfully";
            }
            return false;
        }
    }
}
