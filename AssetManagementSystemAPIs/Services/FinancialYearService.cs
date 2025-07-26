using AssetManagementSystemAPIs.Entities;
using AssetManagementSystemAPIs.Interfaces;
using Microsoft.Extensions.Configuration;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;

namespace AssetManagementSystemAPIs.Services
{
    public class FinancialYearService : IFinancialYearService
    {
        private readonly string _connStr;

        public FinancialYearService(IConfiguration configuration)
        {
            _connStr = configuration.GetConnectionString("MySqlConn");
        }

        public IEnumerable<FinancialYear> GetAllFinancialYears()
        {
            var list = new List<FinancialYear>();
            using var conn = new MySqlConnection(_connStr);
            using var cmd = new MySqlCommand("USP_GetAllFinancialYears", conn)
            {
                CommandType = System.Data.CommandType.StoredProcedure
            };
            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new FinancialYear
                {
                    ID = Convert.ToInt32(reader["ID"]),
                    FinancialYearName = reader["FinancialYearName"].ToString(),
                    YearStart = Convert.ToDateTime(reader["YearStart"]),
                    YearEnd = Convert.ToDateTime(reader["YearEnd"]),
                    IsActive = Convert.ToBoolean(reader["IsActive"])
                });
            }
            return list;
        }

        public FinancialYear GetFinancialYearById(int id)
        {
            FinancialYear year = null;
            using var conn = new MySqlConnection(_connStr);
            using var cmd = new MySqlCommand("USP_GetFinancialYearById", conn)
            {
                CommandType = System.Data.CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@p_ID", id);
            conn.Open();
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                year = new FinancialYear
                {
                    ID = Convert.ToInt32(reader["ID"]),
                    FinancialYearName = reader["FinancialYearName"].ToString(),
                    YearStart = Convert.ToDateTime(reader["YearStart"]),
                    YearEnd = Convert.ToDateTime(reader["YearEnd"]),
                    IsActive = Convert.ToBoolean(reader["IsActive"])
                };
            }
            return year;
        }

        public bool AddFinancialYear(FinancialYear year)
        {
            using var conn = new MySqlConnection(_connStr);
            using var cmd = new MySqlCommand("USP_AddFinancialYear", conn)
            {
                CommandType = System.Data.CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@p_FinancialYearName", year.FinancialYearName);
            cmd.Parameters.AddWithValue("@p_YearStart", year.YearStart);
            cmd.Parameters.AddWithValue("@p_YearEnd", year.YearEnd);
            cmd.Parameters.AddWithValue("@p_IsActive", year.IsActive);
            conn.Open();
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                var message = reader["Message"].ToString();
                return message == "Financial year added successfully";
            }
            return false;
        }

        public bool UpdateFinancialYear(FinancialYear year)
        {
            using var conn = new MySqlConnection(_connStr);
            using var cmd = new MySqlCommand("USP_UpdateFinancialYear", conn)
            {
                CommandType = System.Data.CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@p_ID", year.ID);
            cmd.Parameters.AddWithValue("@p_FinancialYearName", year.FinancialYearName);
            cmd.Parameters.AddWithValue("@p_YearStart", year.YearStart);
            cmd.Parameters.AddWithValue("@p_YearEnd", year.YearEnd);
            cmd.Parameters.AddWithValue("@p_IsActive", year.IsActive);
            conn.Open();
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                var message = reader["Message"].ToString();
                return message == "Financial year updated successfully";
            }
            return false;
        }

        public bool DeleteFinancialYear(int id)
        {
            using var conn = new MySqlConnection(_connStr);
            using var cmd = new MySqlCommand("USP_DeleteFinancialYear", conn)
            {
                CommandType = System.Data.CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@p_ID", id);
            conn.Open();
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                var message = reader["Message"].ToString();
                return message == "Financial year deleted successfully";
            }
            return false;
        }
    }
}
//pragya