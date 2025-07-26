using AssetManagementSystemAPIs.DTOs;
using AssetManagementSystemAPIs.Entities;
using AssetManagementSystemAPIs.Interfaces;
using Microsoft.Extensions.Configuration;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;

namespace AssetManagementSystemAPIs.Services
{
    public class MenuService : IMenuService
    {
        private readonly string _connStr;

        public MenuService(IConfiguration configuration)
        {
            _connStr = configuration.GetConnectionString("MySqlConn");
        }

        public IEnumerable<MenuMaster> GetAllMenus()
        {
            var list = new List<MenuMaster>();
            using var conn = new MySqlConnection(_connStr);
            using var cmd = new MySqlCommand("USP_GetAllMenuMaster", conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new MenuMaster
                {
                    ID = Convert.ToInt32(reader["ID"]),
                    MenuName = reader["MenuName"].ToString(),
                    ParentID = Convert.ToInt32(reader["ParentID"]),
                    Icon = reader["Icon"].ToString(),
                    URL = reader["URL"].ToString(),
                    DisplayOrder = Convert.ToInt32(reader["DisplayOrder"]),
                    IsActive = Convert.ToBoolean(reader["IsActive"])
                });
            }
            return list;
        }

        public MenuMaster GetMenuById(int id)
        {
            MenuMaster menu = null;
            using var conn = new MySqlConnection(_connStr);
            using var cmd = new MySqlCommand("USP_GetMenuMasterById", conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@p_ID", id);
            conn.Open();
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                menu = new MenuMaster
                {
                    ID = Convert.ToInt32(reader["ID"]),
                    MenuName = reader["MenuName"].ToString(),
                    ParentID = Convert.ToInt32(reader["ParentID"]),
                    Icon = reader["Icon"].ToString(),
                    URL = reader["URL"].ToString(),
                    DisplayOrder = Convert.ToInt32(reader["DisplayOrder"]),
                    IsActive = Convert.ToBoolean(reader["IsActive"])
                };
            }
            return menu;
        }

        public bool AddMenu(MenuMaster menu)
        {
            using var conn = new MySqlConnection(_connStr);
            using var cmd = new MySqlCommand("USP_AddMenuMaster", conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@p_MenuName", menu.MenuName);
            cmd.Parameters.AddWithValue("@p_ParentID", menu.ParentID);
            cmd.Parameters.AddWithValue("@p_Icon", menu.Icon);
            cmd.Parameters.AddWithValue("@p_URL", menu.URL);
            cmd.Parameters.AddWithValue("@p_DisplayOrder", menu.DisplayOrder);
            cmd.Parameters.AddWithValue("@p_IsActive", menu.IsActive);

            conn.Open();
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool UpdateMenu(MenuMaster menu)
        {
            using var conn = new MySqlConnection(_connStr);
            using var cmd = new MySqlCommand("USP_UpdateMenuMaster", conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@p_ID", menu.ID);
            cmd.Parameters.AddWithValue("@p_MenuName", menu.MenuName);
            cmd.Parameters.AddWithValue("@p_ParentID", menu.ParentID);
            cmd.Parameters.AddWithValue("@p_Icon", menu.Icon);
            cmd.Parameters.AddWithValue("@p_URL", menu.URL);
            cmd.Parameters.AddWithValue("@p_DisplayOrder", menu.DisplayOrder);
            cmd.Parameters.AddWithValue("@p_IsActive", menu.IsActive);

            conn.Open();
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool DeleteMenu(int id)
        {
            using var conn = new MySqlConnection(_connStr);
            using var cmd = new MySqlCommand("USP_DeleteMenuMaster", conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@p_ID", id);
            conn.Open();
            return cmd.ExecuteNonQuery() > 0;
        }

        public IEnumerable<MenuDto> GetUserMenus(int roleId)
        {
            var flatMenus = new List<MenuDto>();

            using var conn = new MySqlConnection(_connStr);
            string query = @"SELECT m.* FROM MenuMaster m
                             INNER JOIN RoleMenuPermission p ON m.ID = p.MenuID
                             WHERE p.RoleID = @RoleID AND p.CanView = TRUE AND m.IsActive = TRUE
                             ORDER BY m.DisplayOrder ASC";
            using var cmd = new MySqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@RoleID", roleId);
            conn.Open();

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                flatMenus.Add(new MenuDto
                {
                    ID = Convert.ToInt32(reader["ID"]),
                    MenuName = reader["MenuName"].ToString(),
                    ParentID = Convert.ToInt32(reader["ParentID"]),
                    Icon = reader["Icon"].ToString(),
                    URL = reader["URL"].ToString(),
                    DisplayOrder = Convert.ToInt32(reader["DisplayOrder"]),
                    IsActive = Convert.ToBoolean(reader["IsActive"])
                });
            }

            var menuDict = flatMenus.ToDictionary(m => m.ID, m => m);

            foreach (var menu in flatMenus)
            {
                if (menu.ParentID != 0 && menuDict.ContainsKey(menu.ParentID))
                {
                    menuDict[menu.ParentID].Children.Add(menu);
                }
            }

            return flatMenus.Where(m => m.ParentID == 0).OrderBy(m => m.DisplayOrder).ToList();
        }
    }
}
//Ujjwal