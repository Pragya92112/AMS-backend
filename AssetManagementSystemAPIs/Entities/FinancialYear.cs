namespace AssetManagementSystemAPIs.Entities
{
    public class FinancialYear
    {
        public int ID { get; set; }
        public string FinancialYearName { get; set; }
        public string YearStart { get; set; }    
        public string YearEnd { get; set; }       
        public bool IsActive { get; set; }
    }
}
//Pragya