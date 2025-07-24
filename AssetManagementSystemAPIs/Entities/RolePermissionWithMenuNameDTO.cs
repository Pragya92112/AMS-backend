namespace AssetManagementSystemAPIs.Entities
{
    public class RolePermissionWithMenuNameDTO
    {
        public string MenuName { get; set; }
        public bool CanView { get; set; }
        public bool CanAdd { get; set; }
        public bool CanEdit { get; set; }
        public bool CanDelete { get; set; }
    }
}
