using AssetManagementSystemAPIs.Entities;
using System.Collections.Generic;

namespace AssetManagementSystemAPIs.Interfaces
{
    public interface IMaintenanceRequestService
    {
        IEnumerable<MaintenanceRequest> GetAllMaintenanceRequests();
        MaintenanceRequest GetMaintenanceRequestById(int id);
        bool AddMaintenanceRequest(MaintenanceRequest maintenanceRequest);
        bool UpdateMaintenanceRequest(MaintenanceRequest maintenanceRequest);
        bool DeleteMaintenanceRequest(int id);
    }
}

//pragya