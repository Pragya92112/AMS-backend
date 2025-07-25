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
            using var cmd = new MySqlCommand("SELECT * FROM Assets", conn);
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
            using var cmd = new MySqlCommand("SELECT * FROM Assets WHERE ID = @ID", conn);
            cmd.Parameters.AddWithValue("@ID", id);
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
            using var cmd = new MySqlCommand(@"INSERT INTO Assets (
                FinancialYearID, LocationID, SubLocationID, AssetCategoryID, ParentAssetID,
                AssignedUserID, ConditionID, AssetName, AssetNumberMD, AssetNumberHP, SerialNumber,
                Make, ModelNumber, Life, AssetLife, EndOfLife, VendorName, Taggability, TagNumber,
                EPC, MatchingStatus, AssetDescription, Remarks, ClientRemarks,
                CapitalizationDate, BusinessArea, Quantity, OpeningGrossValue, AdditionalCapitalizationValue,
                TotalDepreciableValue, DepreciationLastYear, WDVLastYear, Depreciation,
                AdditionalDepreciation, AccumulatedDepreciation
            ) VALUES (
                @FinancialYearID, @LocationID, @SubLocationID, @AssetCategoryID, @ParentAssetID,
                @AssignedUserID, @ConditionID, @AssetName, @AssetNumberMD, @AssetNumberHP, @SerialNumber,
                @Make, @ModelNumber, @Life, @AssetLife, @EndOfLife, @VendorName, @Taggability, @TagNumber,
                @EPC, @MatchingStatus, @AssetDescription, @Remarks, @ClientRemarks,
                @CapitalizationDate, @BusinessArea, @Quantity, @OpeningGrossValue, @AdditionalCapitalizationValue,
                @TotalDepreciableValue, @DepreciationLastYear, @WDVLastYear, @Depreciation,
                @AdditionalDepreciation, @AccumulatedDepreciation
            )", conn);

            AddParameters(cmd, asset);

            conn.Open();
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool UpdateAsset(Asset asset)
        {
            using var conn = new MySqlConnection(_connStr);
            using var cmd = new MySqlCommand(@"UPDATE Assets SET 
                FinancialYearID = @FinancialYearID,
                LocationID = @LocationID,
                SubLocationID = @SubLocationID,
                AssetCategoryID = @AssetCategoryID,
                ParentAssetID = @ParentAssetID,
                AssignedUserID = @AssignedUserID,
                ConditionID = @ConditionID,
                AssetName = @AssetName,
                AssetNumberMD = @AssetNumberMD,
                AssetNumberHP = @AssetNumberHP,
                SerialNumber = @SerialNumber,
                Make = @Make,
                ModelNumber = @ModelNumber,
                Life = @Life,
                AssetLife = @AssetLife,
                EndOfLife = @EndOfLife,
                VendorName = @VendorName,
                Taggability = @Taggability,
                TagNumber = @TagNumber,
                EPC = @EPC,
                MatchingStatus = @MatchingStatus,
                AssetDescription = @AssetDescription,
                Remarks = @Remarks,
                ClientRemarks = @ClientRemarks,
                CapitalizationDate = @CapitalizationDate,
                BusinessArea = @BusinessArea,
                Quantity = @Quantity,
                OpeningGrossValue = @OpeningGrossValue,
                AdditionalCapitalizationValue = @AdditionalCapitalizationValue,
                TotalDepreciableValue = @TotalDepreciableValue,
                DepreciationLastYear = @DepreciationLastYear,
                WDVLastYear = @WDVLastYear,
                Depreciation = @Depreciation,
                AdditionalDepreciation = @AdditionalDepreciation,
                AccumulatedDepreciation = @AccumulatedDepreciation
                WHERE ID = @ID", conn);

            AddParameters(cmd, asset);
            cmd.Parameters.AddWithValue("@ID", asset.ID);

            conn.Open();
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool DeleteAsset(int id)
        {
            using var conn = new MySqlConnection(_connStr);
            using var cmd = new MySqlCommand("DELETE FROM Assets WHERE ID = @ID", conn);
            cmd.Parameters.AddWithValue("@ID", id);
            conn.Open();
            return cmd.ExecuteNonQuery() > 0;
        }

        private void AddParameters(MySqlCommand cmd, Asset asset)
        {
            cmd.Parameters.AddWithValue("@FinancialYearID", asset.FinancialYearID);
            cmd.Parameters.AddWithValue("@LocationID", asset.LocationID);
            cmd.Parameters.AddWithValue("@SubLocationID", asset.SubLocationID);
            cmd.Parameters.AddWithValue("@AssetCategoryID", asset.AssetCategoryID);
            cmd.Parameters.AddWithValue("@ParentAssetID", (object?)asset.ParentAssetID ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@AssignedUserID", asset.AssignedUserID);
            cmd.Parameters.AddWithValue("@ConditionID", (object?)asset.ConditionID ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@AssetName", asset.AssetName);
            cmd.Parameters.AddWithValue("@AssetNumberMD", asset.AssetNumberMD);
            cmd.Parameters.AddWithValue("@AssetNumberHP", asset.AssetNumberHP);
            cmd.Parameters.AddWithValue("@SerialNumber", asset.SerialNumber);
            cmd.Parameters.AddWithValue("@Make", asset.Make);
            cmd.Parameters.AddWithValue("@ModelNumber", asset.ModelNumber);
            cmd.Parameters.AddWithValue("@Life", asset.Life);
            cmd.Parameters.AddWithValue("@AssetLife", asset.AssetLife);
            cmd.Parameters.AddWithValue("@EndOfLife", (object?)asset.EndOfLife ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@VendorName", asset.VendorName);
            cmd.Parameters.AddWithValue("@Taggability", asset.Taggability);
            cmd.Parameters.AddWithValue("@TagNumber", asset.TagNumber);
            cmd.Parameters.AddWithValue("@EPC", asset.EPC);
            cmd.Parameters.AddWithValue("@MatchingStatus", asset.MatchingStatus);
            cmd.Parameters.AddWithValue("@AssetDescription", asset.AssetDescription);
            cmd.Parameters.AddWithValue("@Remarks", asset.Remarks);
            cmd.Parameters.AddWithValue("@ClientRemarks", asset.ClientRemarks);
            cmd.Parameters.AddWithValue("@CapitalizationDate", (object?)asset.CapitalizationDate ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@BusinessArea", asset.BusinessArea);
            cmd.Parameters.AddWithValue("@Quantity", asset.Quantity);
            cmd.Parameters.AddWithValue("@OpeningGrossValue", asset.OpeningGrossValue);
            cmd.Parameters.AddWithValue("@AdditionalCapitalizationValue", asset.AdditionalCapitalizationValue);
            cmd.Parameters.AddWithValue("@TotalDepreciableValue", asset.TotalDepreciableValue);
            cmd.Parameters.AddWithValue("@DepreciationLastYear", asset.DepreciationLastYear);
            cmd.Parameters.AddWithValue("@WDVLastYear", asset.WDVLastYear);
            cmd.Parameters.AddWithValue("@Depreciation", asset.Depreciation);
            cmd.Parameters.AddWithValue("@AdditionalDepreciation", asset.AdditionalDepreciation);
            cmd.Parameters.AddWithValue("@AccumulatedDepreciation", asset.AccumulatedDepreciation);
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
    }
}

//pragya