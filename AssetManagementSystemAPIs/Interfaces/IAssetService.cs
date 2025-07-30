using AssetManagementSystemAPIs.Entities;
using System.Collections.Generic;

namespace AssetManagementSystemAPIs.Interfaces
{
    public interface IAssetService
    {
        IEnumerable<Asset> GetAllAssets();
        IEnumerable<AssetDetailsDTO> GetAllAssetsWithDetails();

        Asset GetAssetById(int id);
        bool AddAsset(Asset asset);
        bool UpdateAsset(Asset asset);
        bool DeleteAsset(int id);
    }
}

//pragya