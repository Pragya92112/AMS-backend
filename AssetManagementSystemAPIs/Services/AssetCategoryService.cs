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
            using var cmd = new MySqlCommand("SELECT * FROM AssetCategory WHERE Status = TRUE", conn);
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
            using var cmd = new MySqlCommand("SELECT * FROM AssetCategory WHERE ID = @ID", conn);
            cmd.Parameters.AddWithValue("@ID", id);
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
            using var cmd = new MySqlCommand("INSERT INTO AssetCategory (Name, CategoryCode, Description, Status) VALUES (@Name, @CategoryCode, @Description, @Status)", conn);
            cmd.Parameters.AddWithValue("@Name", category.Name);
            cmd.Parameters.AddWithValue("@CategoryCode", category.CategoryCode);
            cmd.Parameters.AddWithValue("@Description", category.Description);
            cmd.Parameters.AddWithValue("@Status", category.Status);
            conn.Open();
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool UpdateCategory(AssetCategory category)
        {
            using var conn = new MySqlConnection(_connStr);
            using var cmd = new MySqlCommand("UPDATE AssetCategory SET Name = @Name, CategoryCode = @CategoryCode, Description = @Description, Status = @Status WHERE ID = @ID", conn);
            cmd.Parameters.AddWithValue("@Name", category.Name);
            cmd.Parameters.AddWithValue("@CategoryCode", category.CategoryCode);
            cmd.Parameters.AddWithValue("@Description", category.Description);
            cmd.Parameters.AddWithValue("@Status", category.Status);
            cmd.Parameters.AddWithValue("@ID", category.ID);
            conn.Open();
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool DeleteCategory(int id)
        {
            using var conn = new MySqlConnection(_connStr);
            using var cmd = new MySqlCommand("UPDATE AssetCategory SET Status = FALSE WHERE ID = @ID", conn);
            cmd.Parameters.AddWithValue("@ID", id);
            conn.Open();
            return cmd.ExecuteNonQuery() > 0;
        }
    }
}

//pragya