using AssetManagementSystemAPIs.Entities;
using System.Collections.Generic;

namespace AssetManagementSystemAPIs.Interfaces
{
    public interface ILocationService
    {
        IEnumerable<Location> GetAllLocations();
        Location GetLocationById(int id);
        bool AddLocation(Location location);
        bool UpdateLocation(Location location);
        bool DeleteLocation(int id);
    }
}


//pragya