using AssetManagementSystemAPIs.Entities;
using AssetManagementSystemAPIs.Interfaces;
using Microsoft.Extensions.Configuration;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;

namespace AssetManagementSystemAPIs.Services
{
    public class AssetService : IAssetService
    {
        private readonly string _connStr;

        public AssetService(IConfiguration configuration)
        {
            _connStr = configuration.GetConnectionString("MySqlConn");
        }

        public IEnumerable<Asset> GetAllAssets()
        {
            var list = new List<Asset>();
            using var conn = new MySqlConnection(_connStr);
            using var cmd = new MySqlCommand("USP_GetAllAssets", conn)
            {
                CommandType = System.Data.CommandType.StoredProcedure
            };
            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(MapAsset(reader));
            }
            return list;
        }

        public Asset GetAssetById(int id)
        {
            Asset asset = null;
            using var conn = new MySqlConnection(_connStr);
            using var cmd = new MySqlCommand("USP_GetAssetById", conn)
            {
                CommandType = System.Data.CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@p_ID", id);
            conn.Open();
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                asset = MapAsset(reader);
            }
            return asset;
        }

        public bool AddAsset(Asset asset)
        {
            using var conn = new MySqlConnection(_connStr);
            using var cmd = new MySqlCommand("USP_AddAsset", conn)
            {
                CommandType = System.Data.CommandType.StoredProcedure
            };
            AddParameters(cmd, asset);
            conn.Open();
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return reader["Message"].ToString() == "Asset added successfully";
            }
            return false;
        }

        public bool UpdateAsset(Asset asset)
        {
            using var conn = new MySqlConnection(_connStr);
            using var cmd = new MySqlCommand("USP_UpdateAsset", conn)
            {
                CommandType = System.Data.CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@p_ID", asset.ID);
            AddParameters(cmd, asset);
            conn.Open();
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return reader["Message"].ToString() == "Asset updated successfully";
            }
            return false;
        }

        public bool DeleteAsset(int id)
        {
            using var conn = new MySqlConnection(_connStr);
            using var cmd = new MySqlCommand("USP_DeleteAsset", conn)
            {
                CommandType = System.Data.CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@p_ID", id);
            conn.Open();
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return reader["Message"].ToString() == "Asset deleted successfully";
            }
            return false;
        }

        private void AddParameters(MySqlCommand cmd, Asset asset)
        {
            cmd.Parameters.AddWithValue("@p_FinancialYearID", asset.FinancialYearID);
            cmd.Parameters.AddWithValue("@p_LocationID", asset.LocationID);
            cmd.Parameters.AddWithValue("@p_SubLocationID", asset.SubLocationID);
            cmd.Parameters.AddWithValue("@p_AssetCategoryID", asset.AssetCategoryID);
            cmd.Parameters.AddWithValue("@p_ParentAssetID", (object?)asset.ParentAssetID ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@p_AssignedUserID", asset.AssignedUserID);
            cmd.Parameters.AddWithValue("@p_ConditionID", (object?)asset.ConditionID ?? DBNull.Value);

            cmd.Parameters.AddWithValue("@p_AssetName", asset.AssetName);
            cmd.Parameters.AddWithValue("@p_AssetNumberMD", asset.AssetNumberMD);
            cmd.Parameters.AddWithValue("@p_AssetNumberHP", asset.AssetNumberHP);
            cmd.Parameters.AddWithValue("@p_SerialNumber", asset.SerialNumber);
            cmd.Parameters.AddWithValue("@p_Make", asset.Make);
            cmd.Parameters.AddWithValue("@p_ModelNumber", asset.ModelNumber);
            cmd.Parameters.AddWithValue("@p_Life", asset.Life);
            cmd.Parameters.AddWithValue("@p_AssetLife", asset.AssetLife);
            cmd.Parameters.AddWithValue("@p_EndOfLife", (object?)asset.EndOfLife ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@p_VendorName", asset.VendorName);
            cmd.Parameters.AddWithValue("@p_Taggability", asset.Taggability);
            cmd.Parameters.AddWithValue("@p_TagNumber", asset.TagNumber);
            cmd.Parameters.AddWithValue("@p_EPC", asset.EPC);
            cmd.Parameters.AddWithValue("@p_MatchingStatus", asset.MatchingStatus);
            cmd.Parameters.AddWithValue("@p_AssetDescription", asset.AssetDescription);
            cmd.Parameters.AddWithValue("@p_Remarks", asset.Remarks);
            cmd.Parameters.AddWithValue("@p_ClientRemarks", asset.ClientRemarks);

            cmd.Parameters.AddWithValue("@p_CapitalizationDate", (object?)asset.CapitalizationDate ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@p_BusinessArea", asset.BusinessArea);
            cmd.Parameters.AddWithValue("@p_Quantity", asset.Quantity);
            cmd.Parameters.AddWithValue("@p_OpeningGrossValue", asset.OpeningGrossValue);
            cmd.Parameters.AddWithValue("@p_AdditionalCapitalizationValue", asset.AdditionalCapitalizationValue);
            cmd.Parameters.AddWithValue("@p_TotalDepreciableValue", asset.TotalDepreciableValue);
            cmd.Parameters.AddWithValue("@p_DepreciationLastYear", asset.DepreciationLastYear);
            cmd.Parameters.AddWithValue("@p_WDVLastYear", asset.WDVLastYear);
            cmd.Parameters.AddWithValue("@p_Depreciation", asset.Depreciation);
            cmd.Parameters.AddWithValue("@p_AdditionalDepreciation", asset.AdditionalDepreciation);
            cmd.Parameters.AddWithValue("@p_AccumulatedDepreciation", asset.AccumulatedDepreciation);
        }

        private Asset MapAsset(MySqlDataReader reader)
        {
            return new Asset
            {
                ID = Convert.ToInt32(reader["ID"]),
                FinancialYearID = Convert.ToInt32(reader["FinancialYearID"]),
                LocationID = Convert.ToInt32(reader["LocationID"]),
                SubLocationID = Convert.ToInt32(reader["SubLocationID"]),
                AssetCategoryID = Convert.ToInt32(reader["AssetCategoryID"]),
                ParentAssetID = reader["ParentAssetID"] == DBNull.Value ? null : Convert.ToInt32(reader["ParentAssetID"]),
                AssignedUserID = Convert.ToInt32(reader["AssignedUserID"]),
                ConditionID = reader["ConditionID"] == DBNull.Value ? null : Convert.ToInt32(reader["ConditionID"]),
                AssetName = reader["AssetName"].ToString(),
                AssetNumberMD = reader["AssetNumberMD"].ToString(),
                AssetNumberHP = reader["AssetNumberHP"].ToString(),
                SerialNumber = reader["SerialNumber"].ToString(),
                Make = reader["Make"].ToString(),
                ModelNumber = reader["ModelNumber"].ToString(),
                Life = reader["Life"].ToString(),
                AssetLife = reader["AssetLife"].ToString(),
                EndOfLife = reader["EndOfLife"] == DBNull.Value ? null : Convert.ToDateTime(reader["EndOfLife"]),
                VendorName = reader["VendorName"].ToString(),
                Taggability = reader["Taggability"].ToString(),
                TagNumber = reader["TagNumber"].ToString(),
                EPC = reader["EPC"].ToString(),
                MatchingStatus = reader["MatchingStatus"].ToString(),
                AssetDescription = reader["AssetDescription"].ToString(),
                Remarks = reader["Remarks"].ToString(),
                ClientRemarks = reader["ClientRemarks"].ToString(),
                CapitalizationDate = reader["CapitalizationDate"] == DBNull.Value ? null : Convert.ToDateTime(reader["CapitalizationDate"]),
                BusinessArea = reader["BusinessArea"].ToString(),
                Quantity = Convert.ToInt32(reader["Quantity"]),
                OpeningGrossValue = Convert.ToDecimal(reader["OpeningGrossValue"]),
                AdditionalCapitalizationValue = Convert.ToDecimal(reader["AdditionalCapitalizationValue"]),
                TotalDepreciableValue = Convert.ToDecimal(reader["TotalDepreciableValue"]),
                DepreciationLastYear = Convert.ToDecimal(reader["DepreciationLastYear"]),
                WDVLastYear = Convert.ToDecimal(reader["WDVLastYear"]),
                Depreciation = Convert.ToDecimal(reader["Depreciation"]),
                AdditionalDepreciation = Convert.ToDecimal(reader["AdditionalDepreciation"]),
                AccumulatedDepreciation = Convert.ToDecimal(reader["AccumulatedDepreciation"])
            };
        }


        public IEnumerable<AssetDetailsDTO> GetAllAssetsWithDetails()
        {
            var list = new List<AssetDetailsDTO>();
            using var conn = new MySqlConnection(_connStr);
            using var cmd = new MySqlCommand("USP_GetAllAssetsWithJoins", conn)
            {
                CommandType = System.Data.CommandType.StoredProcedure
            };
            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                DateTime? endOfLife = DateTime.TryParse(reader["EndOfLife"]?.ToString(), out var parsedEndOfLife) ? parsedEndOfLife : (DateTime?)null;
                DateTime? capDate = DateTime.TryParse(reader["CapitalizationDate"]?.ToString(), out var parsedCapDate) ? parsedCapDate : (DateTime?)null;
                DateTime? yearStart = DateTime.TryParse(reader["YearStart"]?.ToString(), out var parsedYearStart) ? parsedYearStart : (DateTime?)null;
                DateTime? yearEnd = DateTime.TryParse(reader["YearEnd"]?.ToString(), out var parsedYearEnd) ? parsedYearEnd : (DateTime?)null;

                list.Add(new AssetDetailsDTO
                {
                    AssetID = Convert.ToInt32(reader["AssetID"]),
                    AssetName = reader["AssetName"].ToString(),
                    AssetNumberMD = reader["AssetNumberMD"].ToString(),
                    AssetNumberHP = reader["AssetNumberHP"].ToString(),
                    SerialNumber = reader["SerialNumber"].ToString(),
                    Make = reader["Make"].ToString(),
                    ModelNumber = reader["ModelNumber"].ToString(),
                    Life = reader["Life"].ToString(),
                    AssetLife = reader["AssetLife"].ToString(),
                    EndOfLife = endOfLife,
                    VendorName = reader["VendorName"].ToString(),
                    Taggability = reader["Taggability"].ToString(),
                    TagNumber = reader["TagNumber"].ToString(),
                    EPC = reader["EPC"].ToString(),
                    MatchingStatus = reader["MatchingStatus"].ToString(),
                    AssetDescription = reader["AssetDescription"].ToString(),
                    Remarks = reader["Remarks"].ToString(),
                    ClientRemarks = reader["ClientRemarks"].ToString(),
                    CapitalizationDate = capDate,
                    BusinessArea = reader["BusinessArea"].ToString(),
                    Quantity = Convert.ToInt32(reader["Quantity"]),
                    OpeningGrossValue = Convert.ToDecimal(reader["OpeningGrossValue"]),
                    AdditionalCapitalizationValue = Convert.ToDecimal(reader["AdditionalCapitalizationValue"]),
                    TotalDepreciableValue = Convert.ToDecimal(reader["TotalDepreciableValue"]),
                    DepreciationLastYear = Convert.ToDecimal(reader["DepreciationLastYear"]),
                    WDVLastYear = Convert.ToDecimal(reader["WDVLastYear"]),
                    Depreciation = Convert.ToDecimal(reader["Depreciation"]),
                    AdditionalDepreciation = Convert.ToDecimal(reader["AdditionalDepreciation"]),
                    AccumulatedDepreciation = Convert.ToDecimal(reader["AccumulatedDepreciation"]),

                    FinancialYearName = reader["FinancialYearName"].ToString(),
                    YearStart = yearStart,
                    YearEnd = yearEnd,

                    LocationName = reader["LocationName"].ToString(),
                    LocationCode = reader["LocationCode"].ToString(),

                    SubLocationName = reader["SubLocationName"].ToString(),
                    SubLocationCode = reader["SubLocationCode"].ToString(),

                    CategoryName = reader["CategoryName"].ToString(),
                    CategoryCode = reader["CategoryCode"].ToString(),

                    AssignedUserFullName = $"{reader["FirstName"]} {reader["LastName"]}",
                    AssignedUserEmail = reader["Email"].ToString(),

                    ConditionName = reader["ConditionName"]?.ToString()
                });
            }
            return list;
        }



    }
}
//Pragya