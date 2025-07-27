using Microsoft.AspNetCore.Mvc;
using AssetManagementSystemAPIs.Interfaces;
using AssetManagementSystemAPIs.Entities;
using AssetManagementSystemAPIs.Helpers;

namespace AssetManagementSystemAPIs.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderStatusController : ControllerBase
    {
        private readonly IOrderStatusService _orderStatusService;

        public OrderStatusController(IOrderStatusService orderStatusService)
        {
            _orderStatusService = orderStatusService;
        }

        [HttpGet("GetAllOrderStatuses")]
        [PermissionAuthorize("Status", "View")]
        public IActionResult GetAllOrderStatuses()
        {
            var list = _orderStatusService.GetAllStatuses();
            return Ok(new { success = true, data = list });
        }

        [HttpGet("GetOrderStatusById/{id}")]
        [PermissionAuthorize("Status", "View")]
        public IActionResult GetOrderStatusById(int id)
        {
            var status = _orderStatusService.GetStatusById(id);
            if (status == null)
                return NotFound(new { success = false, message = "Order status not found" });

            return Ok(new { success = true, data = status });
        }

        [HttpPost("AddOrderStatus")]
        [PermissionAuthorize("Status", "Add")]
        public IActionResult AddOrderStatus([FromBody] OrderStatus orderStatus)
        {
            if (string.IsNullOrWhiteSpace(orderStatus.Name))
                return BadRequest(new { success = false, message = "Name is required" });

            bool result = _orderStatusService.AddStatus(orderStatus);
            return result
                ? Ok(new { success = true, message = "Order status added successfully" })
                : BadRequest(new { success = false, message = "Failed to add order status" });
        }

        [HttpPut("UpdateOrderStatus")]
        [PermissionAuthorize("Status", "Edit")]
        public IActionResult UpdateOrderStatus([FromBody] OrderStatus orderStatus)
        {
            if (orderStatus.ID <= 0)
                return BadRequest(new { success = false, message = "Invalid Order Status ID" });

            bool result = _orderStatusService.UpdateStatus(orderStatus);
            return result
                ? Ok(new { success = true, message = "Order status updated successfully" })
                : BadRequest(new { success = false, message = "Failed to update order status" });
        }

        [HttpDelete("DeleteOrderStatus/{id}")]
        [PermissionAuthorize("Status", "Delete")]
        public IActionResult DeleteOrderStatus(int id)
        {
            bool result = _orderStatusService.DeleteStatus(id);
            return result
                ? Ok(new { success = true, message = "Order status deleted successfully" })
                : BadRequest(new { success = false, message = "Failed to delete order status" });
        }
    }
}


//Pragya