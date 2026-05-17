using CRM.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace CRM.Controllers
{
    public class ActivityController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        // Constructor để tiêm Database Context vào sử dụng
        public ActivityController(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // 1. Trang hiển thị danh sách Kanban tổng hợp
        public async Task<IActionResult> Index()
        {
            var currentUserId = _userManager.GetUserId(User);

            // Tự động sắp xếp ngày tháng (hàm đã viết trước đó)
            await AutoSortActivitiesByDeadline();

            var query = _context.OpportunityActivities
                .Include(a => a.Opportunity)
                .Include(a => a.Category)
                .AsQueryable();

            // PHÂN QUYỀN HIỂN THỊ
            if (!User.IsInRole("Admin"))
            {
                // Chỉ hiện những hoạt động mà Cơ hội liên quan thuộc về nhân viên đang đăng nhập
                query = query.Where(a => a.Opportunity.StaffId == currentUserId);
            }

            var activities = await query.ToListAsync();
            ViewBag.Categories = await _context.ActivityCategories.OrderBy(x => x.SortOrder).ToListAsync();

            return View(activities);
        }

        // 2. Hàm AJAX xử lý khi kéo thả một thẻ công việc sang cột khác
        [HttpPost]
        public async Task<IActionResult> UpdateActivityStatus(int id, int categoryId) // Hoặc UpdateActivityCategory
        {
            var activity = await _context.OpportunityActivities.FindAsync(id);
            var category = await _context.ActivityCategories.FindAsync(categoryId);

            if (activity != null && category != null)
            {
                activity.CategoryId = categoryId;

                // Tự đổi Deadline theo tên cột
                string catName = category.Name.ToUpper();
                DateTime now = DateTime.Now;

                if (catName.Contains("QUÁ HẠN"))
                {
                    // Nếu kéo vào "Quá hạn", đặt hạn là 1 giờ trước để nó luôn ở trạng thái quá hạn
                    activity.Deadline = now.AddHours(-1);
                }
                else if (catName.Contains("HÔM NAY"))
                {
                    activity.Deadline = now.Date.AddHours(17); // 17h chiều nay
                }
                else if (catName.Contains("NGÀY MAI"))
                {
                    activity.Deadline = now.AddDays(1).Date.AddHours(17); // 17h chiều mai
                }
                else if (catName.Contains("TUẦN NÀY"))
                {
                    // Tìm ngày Chủ Nhật của tuần này
                    int diff = DayOfWeek.Sunday - now.DayOfWeek;
                    if (diff < 0) diff += 7;
                    activity.Deadline = now.AddDays(diff).Date.AddHours(17);
                }
                else if (catName.Contains("THÁNG NÀY"))
                {
                    // Tìm ngày cuối cùng của tháng này
                    int lastDay = DateTime.DaysInMonth(now.Year, now.Month);
                    activity.Deadline = new DateTime(now.Year, now.Month, lastDay, 17, 0, 0);
                }

                _context.Update(activity);
                await _context.SaveChangesAsync();
                return Json(new { success = true });
            }
            return Json(new { success = false });
        }

        // 3. Hàm xóa nhanh một hoạt động (Tùy chọn thêm)
        [HttpPost]
        public async Task<IActionResult> DeleteActivity(int id)
        {
            var activity = await _context.OpportunityActivities.FindAsync(id);
            if (activity == null) return Json(new { success = false });

            _context.OpportunityActivities.Remove(activity);
            await _context.SaveChangesAsync();
            return Json(new { success = true });
        }
        [HttpPost]
        public async Task<IActionResult> UpdateActivityPipeline([FromBody] List<ActivityCategory> stages)
        {
            if (stages == null) return Json(new { success = false, message = "Dữ liệu không hợp lệ." });

            try
            {
                // 1. Lấy danh sách ID gửi từ Client lên (những cái > 0 là đã tồn tại trong DB)
                var incomingIds = stages.Where(s => s.Id > 0).Select(s => s.Id).ToList();

                // 2. XÓA: Tìm những cột có trong DB nhưng không có trong danh sách mới gửi lên
                var toDelete = await _context.ActivityCategories
                    .Where(s => !incomingIds.Contains(s.Id))
                    .ToListAsync();

                if (toDelete.Any())
                {
                    // Lưu ý: Cần cân nhắc việc xử lý các Activity đang thuộc Category bị xóa
                    _context.ActivityCategories.RemoveRange(toDelete);
                }

                // 3. CẬP NHẬT hoặc THÊM MỚI
                foreach (var item in stages)
                {
                    if (item.Id > 0)
                    {
                        // Cập nhật cột đã có
                        var category = await _context.ActivityCategories.FindAsync(item.Id);
                        if (category != null)
                        {
                            category.Name = item.Name;
                            category.Color = item.Color;
                            category.SortOrder = item.SortOrder;
                            _context.Update(category);
                        }
                    }
                    else
                    {
                        // Thêm mới hoàn toàn (Id = 0)
                        var newCategory = new ActivityCategory
                        {
                            Name = item.Name,
                            Color = item.Color,
                            SortOrder = item.SortOrder
                        };
                        _context.Add(newCategory);
                    }
                }

                await _context.SaveChangesAsync();
                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }
        [HttpGet]
        public async Task<IActionResult> GetActivityDetail(int id)
        {
            try
            {
                var activity = await _context.OpportunityActivities
                    .Include(a => a.Category) // Lấy thông tin màu sắc/tên cột
                    .Include(a => a.Opportunity) // Lấy thông tin cơ hội
                        .ThenInclude(o => o.Customer) // Lấy thông tin khách hàng từ cơ hội
                    .FirstOrDefaultAsync(a => a.Id == id);

                if (activity == null)
                {
                    return Json(new { success = false, message = "Không tìm thấy hoạt động này." });
                }

                // Trả về dữ liệu đã được định dạng để JavaScript dễ sử dụng
                return Json(new
                {
                    success = true,
                    data = new
                    {
                        content = activity.Content,
                        deadlineFormatted = activity.Deadline?.ToString("dd/MM/yyyy HH:mm"),
                        categoryName = activity.Category?.Name,
                        categoryColor = activity.Category?.Color,
                        opportunityTitle = activity.Opportunity?.Title,
                        customerName = activity.Opportunity?.Customer?.Name ?? "Khách lẻ"
                    }
                });
            }
            catch (System.Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }
        private async Task AutoSortActivitiesByDeadline()
        {
            // Lấy tất cả hoạt động có chứa Deadline
            var activities = await _context.OpportunityActivities.Where(a => a.Deadline != null).ToListAsync();
            var categories = await _context.ActivityCategories.ToListAsync();

            var now = DateTime.Now;
            var today = now.Date;
            var tomorrow = today.AddDays(1);

            // Tính toán ngày đầu tuần và cuối tuần hiện tại
            int diff = (7 + (now.DayOfWeek - DayOfWeek.Monday)) % 7;
            DateTime startOfWeek = today.AddDays(-1 * diff).Date;
            DateTime endOfWeek = startOfWeek.AddDays(7).AddSeconds(-1);

            bool hasChanges = false;

            foreach (var act in activities)
            {
                var dl = act.Deadline.Value;
                int? targetCategoryId = null;

                // KIỂM TRA ĐIỀU KIỆN ĐỂ XẾP CỘT (Dựa vào chữ chứa trong tên cột)
                if (dl < now)
                {
                    targetCategoryId = categories.FirstOrDefault(c => c.Name.ToLower().Contains("quá hạn"))?.Id;
                }
                else if (dl.Date == today)
                {
                    targetCategoryId = categories.FirstOrDefault(c => c.Name.ToLower().Contains("hôm nay"))?.Id;
                }
                else if (dl.Date == tomorrow)
                {
                    targetCategoryId = categories.FirstOrDefault(c => c.Name.ToLower().Contains("ngày mai"))?.Id;
                }
                else if (dl >= startOfWeek && dl <= endOfWeek)
                {
                    targetCategoryId = categories.FirstOrDefault(c => c.Name.ToLower().Contains("tuần này"))?.Id;
                }
                else if (dl.Month == now.Month && dl.Year == now.Year)
                {
                    targetCategoryId = categories.FirstOrDefault(c => c.Name.ToLower().Contains("tháng này"))?.Id;
                }

                // Nếu tìm thấy cột phù hợp VÀ thẻ đang nằm sai cột -> Chuyển cột và lưu lại
                if (targetCategoryId.HasValue && act.CategoryId != targetCategoryId.Value)
                {
                    act.CategoryId = targetCategoryId.Value;
                    _context.Update(act);
                    hasChanges = true;
                }
            }

            // Nếu có sự thay đổi (có thẻ bị nhảy cột) thì lưu vào Database
            if (hasChanges)
            {
                await _context.SaveChangesAsync();
            }
        }
    }

}