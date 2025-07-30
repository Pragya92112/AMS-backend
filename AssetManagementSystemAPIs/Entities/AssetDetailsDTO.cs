namespace AssetManagementSystemAPIs.Entities
{
    public class AssetDetailsDTO
    {
        public int AssetID { get; set; }
        public string AssetName { get; set; }
        public string AssetNumberMD { get; set; }
        public string AssetNumberHP { get; set; }
        public string SerialNumber { get; set; }
        public string Make { get; set; }
        public string ModelNumber { get; set; }
        public string Life { get; set; }
        public string AssetLife { get; set; }
        public DateTime? EndOfLife { get; set; }
        public string VendorName { get; set; }
        public string Taggability { get; set; }
        public string TagNumber { get; set; }
        public string EPC { get; set; }
        public string MatchingStatus { get; set; }
        public string AssetDescription { get; set; }
        public string Remarks { get; set; }
        public string ClientRemarks { get; set; }
        public DateTime? CapitalizationDate { get; set; }
        public string BusinessArea { get; set; }
        public int Quantity { get; set; }
        public decimal OpeningGrossValue { get; set; }
        public decimal AdditionalCapitalizationValue { get; set; }
        public decimal TotalDepreciableValue { get; set; }
        public decimal DepreciationLastYear { get; set; }
        public decimal WDVLastYear { get; set; }
        public decimal Depreciation { get; set; }
        public decimal AdditionalDepreciation { get; set; }
        public decimal AccumulatedDepreciation { get; set; }

        public string FinancialYearName { get; set; }
        public DateTime? YearStart { get; set; }    // ✅ Changed to nullable
        public DateTime? YearEnd { get; set; }      // ✅ Changed to nullable

        public string LocationName { get; set; }
        public string LocationCode { get; set; }

        public string SubLocationName { get; set; }
        public string SubLocationCode { get; set; }

        public string CategoryName { get; set; }
        public string CategoryCode { get; set; }

        public string AssignedUserFullName { get; set; }
        public string AssignedUserEmail { get; set; }

        public string ConditionName { get; set; }
    }
}
