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
            using var cmd = new MySqlCommand("USP_Department_GetAll", conn)
            {
                CommandType = System.Data.CommandType.StoredProcedure
            };
            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new Department
                {
                    ID = Convert.ToInt32(reader["ID"]),
                    DepartmentName = reader["DepartmentName"].ToString(),
                    IsActive = Convert.ToBoolean(reader["IsActive"])
                });
            }
            return list;
        }

        public Department GetDepartmentById(int id)
        {
            Department department = null;
            using var conn = new MySqlConnection(_connStr);
            using var cmd = new MySqlCommand("USP_Department_GetById", conn)
            {
                CommandType = System.Data.CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@p_ID", id);
            conn.Open();
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                department = new Department
                {
                    ID = Convert.ToInt32(reader["ID"]),
                    DepartmentName = reader["DepartmentName"].ToString(),
                    IsActive = Convert.ToBoolean(reader["IsActive"])
                };
            }
            return department;
        }

        public bool AddDepartment(Department department)
        {
            using var conn = new MySqlConnection(_connStr);
            using var cmd = new MySqlCommand("USP_Department_Insert", conn)
            {
                CommandType = System.Data.CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@p_DepartmentName", department.DepartmentName);
            cmd.Parameters.AddWithValue("@p_IsActive", department.IsActive);
            conn.Open();
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool UpdateDepartment(Department department)
        {
            using var conn = new MySqlConnection(_connStr);
            using var cmd = new MySqlCommand("USP_Department_Update", conn)
            {
                CommandType = System.Data.CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@p_ID", department.ID);
            cmd.Parameters.AddWithValue("@p_DepartmentName", department.DepartmentName);
            cmd.Parameters.AddWithValue("@p_IsActive", department.IsActive);
            conn.Open();
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool DeleteDepartment(int id)
        {
            using var conn = new MySqlConnection(_connStr);
            using var cmd = new MySqlCommand("USP_Department_Delete", conn)
            {
                CommandType = System.Data.CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@p_ID", id);
            conn.Open();
            return cmd.ExecuteNonQuery() > 0;
        }
    }
}
