using AssetManagementSystemAPIs.Entities;
using System.Collections.Generic;

namespace AssetManagementSystemAPIs.Interfaces
{
    public interface ITransferRequestService
    {
        IEnumerable<TransferRequest> GetAllTransferRequests();
        TransferRequest GetTransferRequestById(int id);
        bool AddTransferRequest(TransferRequest transferRequest);
        bool UpdateTransferRequest(TransferRequest transferRequest);
        bool DeleteTransferRequest(int id);
    }
}

//pragya