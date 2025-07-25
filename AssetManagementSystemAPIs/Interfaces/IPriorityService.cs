using AssetManagementSystemAPIs.Entities;
using System.Collections.Generic;

namespace AssetManagementSystemAPIs.Interfaces
{
    public interface IPriorityService
    {
        IEnumerable<Priority> GetAllPriorities();
        Priority GetPriorityById(int id);
        bool AddPriority(Priority priority);
        bool UpdatePriority(Priority priority);
        bool DeletePriority(int id);
    }
}

//pragya