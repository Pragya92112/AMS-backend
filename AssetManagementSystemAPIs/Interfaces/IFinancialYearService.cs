using AssetManagementSystemAPIs.Entities;
using System.Collections.Generic;

namespace AssetManagementSystemAPIs.Interfaces
{
    public interface IFinancialYearService
    {
        IEnumerable<FinancialYear> GetAllFinancialYears();
        FinancialYear GetFinancialYearById(int id);
        bool AddFinancialYear(FinancialYear financialYear);
        bool UpdateFinancialYear(FinancialYear financialYear);
        bool DeleteFinancialYear(int id);
    }
}

//pragya