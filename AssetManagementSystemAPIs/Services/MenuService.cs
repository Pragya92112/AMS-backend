using AssetManagementSystemAPIs.DTOs;
using AssetManagementSystemAPIs.Entities;
using AssetManagementSystemAPIs.Interfaces;
using Microsoft.Extensions.Configuration;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;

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
            using var cmd = new MySqlCommand("SELECT * FROM MenuMaster WHERE IsActive = TRUE", conn);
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
            using var cmd = new MySqlCommand("SELECT * FROM MenuMaster WHERE ID = @ID", conn);
            cmd.Parameters.AddWithValue("@ID", id);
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
            using var cmd = new MySqlCommand(@"INSERT INTO MenuMaster 
            (MenuName, ParentID, Icon, URL, DisplayOrder, IsActive) 
            VALUES (@MenuName, @ParentID, @Icon, @URL, @DisplayOrder, @IsActive)", conn);

            cmd.Parameters.AddWithValue("@MenuName", menu.MenuName);
            cmd.Parameters.AddWithValue("@ParentID", menu.ParentID);
            cmd.Parameters.AddWithValue("@Icon", menu.Icon);
            cmd.Parameters.AddWithValue("@URL", menu.URL);
            cmd.Parameters.AddWithValue("@DisplayOrder", menu.DisplayOrder);
            cmd.Parameters.AddWithValue("@IsActive", menu.IsActive);

            conn.Open();
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool UpdateMenu(MenuMaster menu)
        {
            using var conn = new MySqlConnection(_connStr);
            using var cmd = new MySqlCommand(@"UPDATE MenuMaster SET 
                MenuName = @MenuName, ParentID = @ParentID, Icon = @Icon, 
                URL = @URL, DisplayOrder = @DisplayOrder, IsActive = @IsActive
                WHERE ID = @ID", conn);

            cmd.Parameters.AddWithValue("@MenuName", menu.MenuName);
            cmd.Parameters.AddWithValue("@ParentID", menu.ParentID);
            cmd.Parameters.AddWithValue("@Icon", menu.Icon);
            cmd.Parameters.AddWithValue("@URL", menu.URL);
            cmd.Parameters.AddWithValue("@DisplayOrder", menu.DisplayOrder);
            cmd.Parameters.AddWithValue("@IsActive", menu.IsActive);
            cmd.Parameters.AddWithValue("@ID", menu.ID);

            conn.Open();
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool DeleteMenu(int id)
        {
            using var conn = new MySqlConnection(_connStr);
            using var cmd = new MySqlCommand("UPDATE MenuMaster SET IsActive = FALSE WHERE ID = @ID", conn);
            cmd.Parameters.AddWithValue("@ID", id);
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

            // Build nested menu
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