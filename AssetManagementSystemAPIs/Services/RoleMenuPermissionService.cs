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
            using var cmd = new MySqlCommand("USP_GetPermissionsByRole", conn)
            {
                CommandType = System.Data.CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@p_RoleID", roleId);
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
                // First delete old permissions
                using var deleteCmd = new MySqlCommand("USP_DeletePermissionsByRole", conn, transaction)
                {
                    CommandType = System.Data.CommandType.StoredProcedure
                };
                deleteCmd.Parameters.AddWithValue("@p_RoleID", roleId);
                deleteCmd.ExecuteNonQuery();

                // Then insert updated permissions
                foreach (var perm in permissions)
                {
                    using var insertCmd = new MySqlCommand("USP_AddRoleMenuPermission", conn, transaction)
                    {
                        CommandType = System.Data.CommandType.StoredProcedure
                    };

                    insertCmd.Parameters.AddWithValue("@p_RoleID", roleId);
                    insertCmd.Parameters.AddWithValue("@p_MenuID", perm.MenuID);
                    insertCmd.Parameters.AddWithValue("@p_CanView", perm.CanView);
                    insertCmd.Parameters.AddWithValue("@p_CanAdd", perm.CanAdd);
                    insertCmd.Parameters.AddWithValue("@p_CanEdit", perm.CanEdit);
                    insertCmd.Parameters.AddWithValue("@p_CanDelete", perm.CanDelete);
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
            using var cmd = new MySqlCommand("USP_GetRoleMenuPermissionsWithMenuNames", conn)
            {
                CommandType = System.Data.CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@p_RoleID", roleId);
            conn.Open();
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
//ujjwal