
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SV22T1020143.Admin;
using SV22T1020143.BusinessLayers;
using SV22T1020143.Models.Sales;

namespace SV22T1020143.Shop.Controllers
{
    /// <summary>
    /// Controller quản lý đơn hàng của khách hàng
    /// Bao gồm: xem danh sách, xem chi tiết và hủy đơn hàng
    /// </summary>
    [Authorize]
    public class OrderController : Controller
    {
        /// <summary>
        /// Hiển thị danh sách đơn hàng của khách hàng
        /// Có hỗ trợ phân trang và lọc theo trạng thái
        /// </summary>
        /// <param name="page">Trang hiện tại</param>
        /// <param name="status">Trạng thái đơn hàng (tùy chọn)</param>
        [HttpGet]
        public async Task<IActionResult> Index(int page = 1, int? status = null)
        {
            // Lấy thông tin user đang đăng nhập
            var user = User.GetUserData();
            int customerId = int.Parse(user?.UserId ?? "0");

            // Tạo điều kiện tìm kiếm đơn hàng
            var input = new OrderSearchInput
            {
                Page = page,
                PageSize = 10,
                SearchValue = "",
                Status = status.HasValue ? (OrderStatusEnum)status.Value : null
            };

            // Lấy danh sách đơn hàng từ database
            var orders = await SalesDataService.ListOrdersAsync(input);

            // Truyền trạng thái hiện tại sang View
            ViewBag.CurrentStatus = status;

            // Trả dữ liệu sang View
            return View(orders);
        }

        /// <summary>
        /// Hiển thị chi tiết một đơn hàng
        /// Chỉ cho phép chủ đơn hàng xem
        /// </summary>
        /// <param name="id">Mã đơn hàng</param>
        [HttpGet]
        public async Task<IActionResult> Detail(int id)
        {
            // Lấy thông tin đơn hàng
            var order = await SalesDataService.GetOrderAsync(id);
            if (order == null)
            {
                return RedirectToAction("Index");
            }

            // Kiểm tra quyền: chỉ chủ đơn hàng được xem
            var user = User.GetUserData();
            int customerId = int.Parse(user?.UserId ?? "0");

            if (order.CustomerID != customerId)
            {
                return RedirectToAction("AccessDenied", "Account");
            }

            // Lấy danh sách chi tiết sản phẩm trong đơn hàng
            var details = await SalesDataService.ListDetailsAsync(id);

            // Gửi dữ liệu chi tiết sang View
            ViewBag.Details = details;

            return View(order);
        }

        /// <summary>
        /// Hủy đơn hàng
        /// Chỉ cho phép hủy khi đơn hàng đang ở trạng thái "New"
        /// </summary>
        /// <param name="id">Mã đơn hàng</param>
        [HttpPost]
        public async Task<IActionResult> Cancel(int id)
        {
            // Lấy thông tin đơn hàng
            var order = await SalesDataService.GetOrderAsync(id);
            if (order == null)
            {
                return RedirectToAction("Index");
            }

            // Lấy thông tin user hiện tại
            var user = User.GetUserData();
            int customerId = int.Parse(user?.UserId ?? "0");

            // Kiểm tra quyền và trạng thái đơn hàng
            if (order.CustomerID != customerId || order.Status != OrderStatusEnum.New)
            {
                TempData["Error"] = "Không thể hủy đơn hàng này";
                return RedirectToAction("Detail", new { id });
            }

            // Gọi hàm hủy đơn hàng trong database
            bool result = await SalesDataService.CancelOrderAsync(id, customerId);

            if (result)
            {
                TempData["Success"] = "Đã hủy đơn hàng thành công";
            }
            else
            {
                TempData["Error"] = "Hủy đơn hàng thất bại";
            }

            // Quay lại trang chi tiết đơn hàng
            return RedirectToAction("Detail", new { id });
        }
    }
}

