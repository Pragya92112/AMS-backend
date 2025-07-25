using AssetManagementSystemAPIs.Entities;

namespace AssetManagementSystemAPIs.Interfaces
{
    public interface IAssetCategoryService
    {
        IEnumerable<AssetCategory> GetAllCategories();
        AssetCategory GetCategoryById(int id);
        bool AddCategory(AssetCategory category);
        bool UpdateCategory(AssetCategory category);
        bool DeleteCategory(int id);
    }
}

//pragya