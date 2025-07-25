using AssetManagementSystemAPIs.Entities;
using AssetManagementSystemAPIs.Interfaces;
using Microsoft.Extensions.Configuration;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;

namespace AssetManagementSystemAPIs.Services
{
    public class RoleMenuPermissionService : IRoleMenuPermissionService
    {
        private readonly string _connStr;

        public RoleMenuPermissionService(IConfiguration configuration)
        {
            _connStr = configuration.GetConnectionString("MySqlConn");
        }

        public IEnumerable<RoleMenuPermission> GetPermissionsByRole(int roleId)
        {
            var list = new List<RoleMenuPermission>();
            using var conn = new MySqlConnection(_connStr);
            using var cmd = new MySqlCommand("SELECT * FROM RoleMenuPermission WHERE RoleID = @RoleID", conn);
            cmd.Parameters.AddWithValue("@RoleID", roleId);
            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new RoleMenuPermission
                {
                    ID = Convert.ToInt32(reader["ID"]),
                    RoleID = Convert.ToInt32(reader["RoleID"]),
                    MenuID = Convert.ToInt32(reader["MenuID"]),
                    CanView = Convert.ToBoolean(reader["CanView"]),
                    CanAdd = Convert.ToBoolean(reader["CanAdd"]),
                    CanEdit = Convert.ToBoolean(reader["CanEdit"]),
                    CanDelete = Convert.ToBoolean(reader["CanDelete"])
                });
            }
            return list;
        }

        public bool UpdatePermissions(int roleId, List<RoleMenuPermission> permissions)
        {
            using var conn = new MySqlConnection(_connStr);
            conn.Open();
            using var transaction = conn.BeginTransaction();

            try
            {
                var deleteCmd = new MySqlCommand("DELETE FROM RoleMenuPermission WHERE RoleID = @RoleID", conn, transaction);
                deleteCmd.Parameters.AddWithValue("@RoleID", roleId);
                deleteCmd.ExecuteNonQuery();

                foreach (var perm in permissions)
                {
                    var insertCmd = new MySqlCommand(@"
                        INSERT INTO RoleMenuPermission (RoleID, MenuID, CanView, CanAdd, CanEdit, CanDelete)
                        VALUES (@RoleID, @MenuID, @CanView, @CanAdd, @CanEdit, @CanDelete)", conn, transaction);

                    insertCmd.Parameters.AddWithValue("@RoleID", roleId);
                    insertCmd.Parameters.AddWithValue("@MenuID", perm.MenuID);
                    insertCmd.Parameters.AddWithValue("@CanView", perm.CanView);
                    insertCmd.Parameters.AddWithValue("@CanAdd", perm.CanAdd);
                    insertCmd.Parameters.AddWithValue("@CanEdit", perm.CanEdit);
                    insertCmd.Parameters.AddWithValue("@CanDelete", perm.CanDelete);
                    insertCmd.ExecuteNonQuery();
                }

                transaction.Commit();
                return true;
            }
            catch
            {
                transaction.Rollback();
                return false;
            }
        }





        public List<RoleMenuPermissionView> GetRoleMenuPermissionsWithMenuNames(int roleId)
        {
            var list = new List<RoleMenuPermissionView>();

            using var conn = new MySqlConnection(_connStr);
            conn.Open();

            string query = @"
        SELECT 
            mm.ID AS MenuID,
            mm.MenuName,
            mm.ParentID,
            IFNULL(rmp.CanView, FALSE) AS CanView,
            IFNULL(rmp.CanAdd, FALSE) AS CanAdd,
            IFNULL(rmp.CanEdit, FALSE) AS CanEdit,
            IFNULL(rmp.CanDelete, FALSE) AS CanDelete
        FROM 
            MenuMaster mm
        LEFT JOIN 
            RoleMenuPermission rmp 
            ON mm.ID = rmp.MenuID AND rmp.RoleID = @RoleID
        WHERE 
            mm.IsActive = TRUE
        ORDER BY 
            mm.ParentID, mm.DisplayOrder;";

            using var cmd = new MySqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@RoleID", roleId);

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new RoleMenuPermissionView
                {
                    MenuID = Convert.ToInt32(reader["MenuID"]),
                    MenuName = reader["MenuName"].ToString(),
                    ParentID = Convert.ToInt32(reader["ParentID"]),
                    CanView = Convert.ToBoolean(reader["CanView"]),
                    CanAdd = Convert.ToBoolean(reader["CanAdd"]),
                    CanEdit = Convert.ToBoolean(reader["CanEdit"]),
                    CanDelete = Convert.ToBoolean(reader["CanDelete"])
                });
            }

            return list;
        }

    }
}
// ujjwal