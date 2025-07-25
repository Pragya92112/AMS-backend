namespace AssetManagementSystemAPIs.Entities
{
    public class FinancialYear
    {
        public int ID { get; set; }
        public string FinancialYearName { get; set; }
        public DateTime YearStart { get; set; }
        public DateTime YearEnd { get; set; }
        public bool IsActive { get; set; }
    }
}

//pragya