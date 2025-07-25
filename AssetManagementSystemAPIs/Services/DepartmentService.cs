using AssetManagementSystemAPIs.Entities;
using AssetManagementSystemAPIs.Interfaces;
using Microsoft.Extensions.Configuration;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;

namespace AssetManagementSystemAPIs.Services
{
    public class DepartmentService : IDepartmentService
    {
        private readonly string _connStr;

        public DepartmentService(IConfiguration configuration)
        {
            _connStr = configuration.GetConnectionString("MySqlConn");
        }

        public IEnumerable<Department> GetAllDepartments()
        {
            var list = new List<Department>();
            using var conn = new MySqlConnection(_connStr);
            using var cmd = new MySqlCommand("SELECT * FROM `Department` WHERE IsActive = TRUE", conn);
            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new Department
                {
                    ID = Convert.ToInt32(reader["ID"]),
                    DepartmentName = reader["Name"].ToString(),
                    IsActive = Convert.ToBoolean(reader["IsActive"])
                });
            }
            return list;
        }

        public Department GetDepartmentById(int id)
        {
            Department department = null;
            using var conn = new MySqlConnection(_connStr);
            using var cmd = new MySqlCommand("SELECT * FROM `Department` WHERE ID = @ID", conn);
            cmd.Parameters.AddWithValue("@ID", id);
            conn.Open();
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                department = new Department
                {
                    ID = Convert.ToInt32(reader["ID"]),
                    DepartmentName = reader["Name"].ToString(),
                    IsActive = Convert.ToBoolean(reader["IsActive"])
                };
            }
            return department;
        }

        public bool AddDepartment(Department department)
        {
            using var conn = new MySqlConnection(_connStr);
            using var cmd = new MySqlCommand("INSERT INTO `Department` (Name, IsActive) VALUES (@Name, @IsActive)", conn);
            cmd.Parameters.AddWithValue("@Name", department.DepartmentName);
            cmd.Parameters.AddWithValue("@IsActive", department.IsActive);
            conn.Open();
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool UpdateDepartment(Department department)
        {
            using var conn = new MySqlConnection(_connStr);
            using var cmd = new MySqlCommand("UPDATE `Department` SET Name = @Name, IsActive = @IsActive WHERE ID = @ID", conn);
            cmd.Parameters.AddWithValue("@Name", department.DepartmentName);
            cmd.Parameters.AddWithValue("@IsActive", department.IsActive);
            cmd.Parameters.AddWithValue("@ID", department.ID);
            conn.Open();
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool DeleteDepartment(int id)
        {
            using var conn = new MySqlConnection(_connStr);
            using var cmd = new MySqlCommand("UPDATE `Department` SET IsActive = FALSE WHERE ID = @ID", conn);
            cmd.Parameters.AddWithValue("@ID", id);
            conn.Open();
            return cmd.ExecuteNonQuery() > 0;
        }
    }
}

//pragya