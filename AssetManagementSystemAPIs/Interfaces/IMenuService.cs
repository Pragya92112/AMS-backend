using AssetManagementSystemAPIs.DTOs;
using AssetManagementSystemAPIs.Entities;
using System.Collections.Generic;

namespace AssetManagementSystemAPIs.Interfaces
{
    public interface IMenuService
    {
        IEnumerable<MenuMaster> GetAllMenus();
        IEnumerable<MenuDto> GetUserMenus(int roleId);
        MenuMaster GetMenuById(int id);
        bool AddMenu(MenuMaster menu);
        bool UpdateMenu(MenuMaster menu);
        bool DeleteMenu(int id);
    }
}


//Ujjwal
