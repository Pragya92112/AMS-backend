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
            using var cmd = new MySqlCommand("SELECT * FROM FinancialYear WHERE IsActive = TRUE", conn);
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
            using var cmd = new MySqlCommand("SELECT * FROM FinancialYear WHERE ID = @ID", conn);
            cmd.Parameters.AddWithValue("@ID", id);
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
            using var cmd = new MySqlCommand(@"INSERT INTO FinancialYear 
                (FinancialYearName, YearStart, YearEnd, IsActive) 
                VALUES 
                (@FinancialYearName, @YearStart, @YearEnd, @IsActive)", conn);

            cmd.Parameters.AddWithValue("@FinancialYearName", year.FinancialYearName);
            cmd.Parameters.AddWithValue("@YearStart", year.YearStart);
            cmd.Parameters.AddWithValue("@YearEnd", year.YearEnd);
            cmd.Parameters.AddWithValue("@IsActive", year.IsActive);
            conn.Open();
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool UpdateFinancialYear(FinancialYear year)
        {
            using var conn = new MySqlConnection(_connStr);
            using var cmd = new MySqlCommand(@"UPDATE FinancialYear SET 
                FinancialYearName = @FinancialYearName,
                YearStart = @YearStart,
                YearEnd = @YearEnd,
                IsActive = @IsActive 
                WHERE ID = @ID", conn);

            cmd.Parameters.AddWithValue("@FinancialYearName", year.FinancialYearName);
            cmd.Parameters.AddWithValue("@YearStart", year.YearStart);
            cmd.Parameters.AddWithValue("@YearEnd", year.YearEnd);
            cmd.Parameters.AddWithValue("@IsActive", year.IsActive);
            cmd.Parameters.AddWithValue("@ID", year.ID);
            conn.Open();
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool DeleteFinancialYear(int id)
        {
            using var conn = new MySqlConnection(_connStr);
            using var cmd = new MySqlCommand("UPDATE FinancialYear SET IsActive = FALSE WHERE ID = @ID", conn);
            cmd.Parameters.AddWithValue("@ID", id);
            conn.Open();
            return cmd.ExecuteNonQuery() > 0;
        }
    }
}

//pragya