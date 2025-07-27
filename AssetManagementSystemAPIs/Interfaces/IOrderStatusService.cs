using AssetManagementSystemAPIs.Entities;

namespace AssetManagementSystemAPIs.Interfaces
{
    public interface IOrderStatusService
    {
        IEnumerable<OrderStatus> GetAllStatuses();
        OrderStatus GetStatusById(int id);
        bool AddStatus(OrderStatus status);
        bool UpdateStatus(OrderStatus status);
        bool DeleteStatus(int id);
    }
}

//Pragya