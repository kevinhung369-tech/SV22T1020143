using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SV22T1020143.Admin;
using SV22T1020143.BusinessLayers;
using SV22T1020143.Models.Sales;

namespace SV22T1020143.Shop.Controllers
{
    [Authorize]
    public class OrderController : Controller
    {
        [HttpGet]
        public async Task<IActionResult> Index(int page = 1, int? status = null)
        {
            var user = User.GetUserData();
            int customerId = int.Parse(user?.UserId ?? "0");

            var input = new OrderSearchInput
            {
                Page = page,
                PageSize = 10,
                SearchValue = "",
                Status = status.HasValue ? (OrderStatusEnum)status.Value : null
            };

            // Lấy danh sách đơn hàng của khách hàng
            var orders = await SalesDataService.ListOrdersAsync(input);

            // Lọc theo customer (cần thêm method trong OrderRepository)
            // Tạm thời lấy tất cả và lọc ở view
            ViewBag.CurrentStatus = status;
            return View(orders);
        }

        [HttpGet]
        public async Task<IActionResult> Detail(int id)
        {
            var order = await SalesDataService.GetOrderAsync(id);
            if (order == null)
            {
                return RedirectToAction("Index");
            }

            // Kiểm tra quyền: chỉ chủ nhân của đơn hàng mới được xem
            var user = User.GetUserData();
            int customerId = int.Parse(user?.UserId ?? "0");
            if (order.CustomerID != customerId)
            {
                return RedirectToAction("AccessDenied", "Account");
            }

            var details = await SalesDataService.ListDetailsAsync(id);
            ViewBag.Details = details;

            return View(order);
        }

        [HttpPost]
        public async Task<IActionResult> Cancel(int id)
        {
            var order = await SalesDataService.GetOrderAsync(id);
            if (order == null)
            {
                return RedirectToAction("Index");
            }

            // Kiểm tra quyền và trạng thái (chỉ hủy khi đơn hàng đang chờ duyệt)
            var user = User.GetUserData();
            int customerId = int.Parse(user?.UserId ?? "0");
            if (order.CustomerID != customerId || order.Status != OrderStatusEnum.New)
            {
                TempData["Error"] = "Không thể hủy đơn hàng này";
                return RedirectToAction("Detail", new { id });
            }

            // Hủy đơn hàng (customerID là employeeID tạm thời)
            bool result = await SalesDataService.CancelOrderAsync(id, customerId);
            if (result)
            {
                TempData["Success"] = "Đã hủy đơn hàng thành công";
            }
            else
            {
                TempData["Error"] = "Hủy đơn hàng thất bại";
            }

            return RedirectToAction("Detail", new { id });
        }
    }
}