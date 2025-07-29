using AssetManagementSystemAPIs.Entities;
using System.Collections.Generic;

namespace AssetManagementSystemAPIs.Interfaces
{
    public interface ISubLocationService
    {
        IEnumerable<SubLocation> GetAllSubLocations();
        IEnumerable<SubLocation> GetSubLocationsByLocationId(int locationId);

        SubLocation GetSubLocationById(int id);
        bool AddSubLocation(SubLocation subLocation);
        bool UpdateSubLocation(SubLocation subLocation);
        bool DeleteSubLocation(int id);
    }
}

//pragya