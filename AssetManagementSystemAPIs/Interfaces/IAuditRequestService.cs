using AssetManagementSystemAPIs.Entities;
using System.Collections.Generic;

namespace AssetManagementSystemAPIs.Interfaces
{
    public interface IAuditRequestService
    {
        IEnumerable<AuditRequest> GetAllAuditRequests();
        AuditRequest GetAuditRequestById(int id);
        bool AddAuditRequest(AuditRequest request);
        bool UpdateAuditRequest(AuditRequest request);
        bool DeleteAuditRequest(int id);
    }
}

//Pragya