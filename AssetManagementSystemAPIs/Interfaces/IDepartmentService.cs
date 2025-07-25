using AssetManagementSystemAPIs.Entities;
using System.Collections.Generic;

namespace AssetManagementSystemAPIs.Interfaces
{
    public interface IDepartmentService
    {
        IEnumerable<Department> GetAllDepartments();
        Department GetDepartmentById(int id);
        bool AddDepartment(Department department);
        bool UpdateDepartment(Department department);
        bool DeleteDepartment(int id);
    }
}

//pragya