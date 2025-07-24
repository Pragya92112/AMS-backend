using AssetManagementSystemAPIs.Entities;

namespace AssetManagementSystemAPIs.Interfaces
{
    public interface IConditionService
    {
        IEnumerable<Condition> GetAllConditions();
        Condition GetConditionById(int id);
        bool AddCondition(Condition condition);
        bool UpdateCondition(Condition condition);
        bool DeleteCondition(int id);
    }
}



//Pragya