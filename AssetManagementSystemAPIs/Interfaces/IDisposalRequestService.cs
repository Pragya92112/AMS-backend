using AssetManagementSystemAPIs.Entities;
using System.Collections.Generic;

namespace AssetManagementSystemAPIs.Interfaces
{
    public interface IDisposalRequestService
    {
        IEnumerable<DisposalRequest> GetAllDisposalRequests();
        DisposalRequest GetDisposalRequestById(int id);
        bool AddDisposalRequest(DisposalRequest disposalRequest);
        bool UpdateDisposalRequest(DisposalRequest disposalRequest);
        bool DeleteDisposalRequest(int id);
    }
}

//pragya