using AssetManagementSystemAPIs.Entities;
using System.Collections.Generic;

namespace AssetManagementSystemAPIs.Interfaces
{
    public interface ISubLocationService
    {
        IEnumerable<SubLocation> GetAllSubLocations();
        SubLocation GetSubLocationById(int id);
        bool AddSubLocation(SubLocation subLocation);
        bool UpdateSubLocation(SubLocation subLocation);
        bool DeleteSubLocation(int id);
    }
}

//pragya