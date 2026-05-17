using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using CRM.Models;
using Microsoft.AspNetCore.Identity; // Thêm thư viện này

namespace CRM.Controllers
{
    public class OpportunityController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager; // Thêm UserManager

        // Inject UserManager vào Constructor
        public OpportunityController(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: Opportunity
        public async Task<IActionResult> Index()
        {
            var currentUserId = _userManager.GetUserId(User);

            // Thêm dòng này để phễu luôn mới nhất khi vừa mở trang
            await AutoSortActivitiesByDeadline();

            ViewBag.Stages = await _context.OpportunityStages.OrderBy(s => s.SortOrder).ToListAsync();

            var query = _context.Opportunities
                .Include(o => o.Customer)
                .Include(o => o.Stage)
                .AsQueryable();

            // PHÂN QUYỀN TẠI ĐÂY
            if (!User.IsInRole("Admin"))
            {
                // Chỉ hiện cơ hội mà StaffId khớp với người đang đăng nhập
                query = query.Where(o => o.StaffId == currentUserId);
            }

            return View(await query.ToListAsync());
        }

        // GET: Opportunity/Details/5
        public async Task<IActionResult> Details(int? id)
        {

            if (id == null) return NotFound();
            await AutoSortActivitiesByDeadline();
            var opportunity = await _context.Opportunities
                .Include(o => o.Customer)
                .Include(o => o.Stage)
                .Include(o => o.Staff)
                .Include(o => o.Activities).ThenInclude(a => a.Category)
                .AsNoTracking() // Thêm cái này để tăng tốc độ nạp dữ liệu nếu chỉ xem
                .FirstOrDefaultAsync(m => m.Id == id);

            if (opportunity == null) return NotFound();

            // Đảm bảo lấy đúng danh sách các cột cho Kanban hoạt động con
            ViewBag.ActivityCategories = await _context.ActivityCategories
                .OrderBy(x => x.SortOrder)
                .ToListAsync();

            return View(opportunity);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateActivityStatus(int id, int categoryId) // Hoặc UpdateActivityCategory
        {
            var activity = await _context.OpportunityActivities.FindAsync(id);
            var category = await _context.ActivityCategories.FindAsync(categoryId);

            if (activity != null && category != null)
            {
                activity.CategoryId = categoryId;

                // Tự đổi Deadline theo tên cột
                // Tự đổi Deadline dựa vào từ khóa trong tên cột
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

        // AJAX: Thêm nhanh hoạt động từ Modal
        [HttpPost]
        public async Task<IActionResult> AddActivity(int opportunityId, string content, int categoryId, DateTime deadline)
        {
            // Kiểm tra nội dung trống
            if (string.IsNullOrEmpty(content)) return Json(new { success = false, message = "Nội dung không được để trống" });

            var activity = new OpportunityActivity
            {
                OpportunityId = opportunityId,
                Content = content,
                CategoryId = categoryId,
                Deadline = deadline // Nhận giá trị ngày giờ từ Modal gửi lên
            };

            try
            {
                _context.Add(activity);
                await _context.SaveChangesAsync();
                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        // GET: Opportunity/Create
        public IActionResult Create()
        {
            PopulateDropDownLists();
            return View();
        }
            
        // POST: Opportunity/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Title,Value,ExpectedCloseDate,CustomerId,StageId")] Opportunity opportunity)
        {
            if (ModelState.IsValid)
            {
                // TỰ ĐỘNG GÁN: Cơ hội này thuộc về nhân viên đang đăng nhập
                opportunity.StaffId = _userManager.GetUserId(User);

                // Mặc định cho vào bước đầu tiên của phễu nếu chưa chọn
                if (opportunity.StageId == 0)
                {
                    var firstStage = await _context.OpportunityStages.OrderBy(s => s.SortOrder).FirstOrDefaultAsync();
                    opportunity.StageId = firstStage?.Id ?? 0;
                }

                _context.Add(opportunity);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            PopulateDropDownLists(opportunity);
            return View(opportunity);
        }

        // GET: Opportunity/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var opportunity = await _context.Opportunities.FindAsync(id);
            if (opportunity == null) return NotFound();

            PopulateDropDownLists(opportunity);
            return View(opportunity);
        }

        // POST: Opportunity/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        // Bổ sung StaffId vào danh sách Bind
        public async Task<IActionResult> Edit(int id, [Bind("Id,Title,Value,StageId,ExpectedCloseDate,CustomerId,StaffId")] Opportunity opportunity)
        {
            if (id != opportunity.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(opportunity);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!OpportunityExists(opportunity.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            PopulateDropDownLists(opportunity);
            return View(opportunity);
        }

        // Hàm phụ để nạp các Dropdown (Customer, Stage, Staff)
        private void PopulateDropDownLists(Opportunity opp = null)
        {
            ViewData["CustomerId"] = new SelectList(_context.Customers, "Id", "Name", opp?.CustomerId);
            ViewData["StageId"] = new SelectList(_context.OpportunityStages.OrderBy(s => s.SortOrder), "Id", "Name", opp?.StageId);

            // Nạp danh sách Staff từ AspNetUsers
            var staffList = _userManager.Users.Select(u => new { Id = u.Id, Email = u.Email }).ToList();
            ViewData["StaffList"] = new SelectList(staffList, "Id", "Email", opp?.StaffId);
        }

        // ... Các hàm Delete, UpdatePipeline, UpdateStage giữ nguyên logic cũ ...

        // GET: Opportunity/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var opportunity = await _context.Opportunities
                .Include(o => o.Customer)
                .Include(o => o.Stage)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (opportunity == null) return NotFound();

            return View(opportunity);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var opportunity = await _context.Opportunities.FindAsync(id);
            if (opportunity != null)
            {
                _context.Opportunities.Remove(opportunity);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool OpportunityExists(int id)
        {
            return _context.Opportunities.Any(e => e.Id == id);
        }

        // AJAX POST: Cập nhật nhanh cấu hình phễu từ Modal
        [HttpPost]
        public async Task<IActionResult> UpdatePipeline([FromBody] List<OpportunityStage> stages)
        {
            if (stages == null) return Json(new { success = false });

            try
            {
                var incomingIds = stages.Where(s => s.Id > 0).Select(s => s.Id).ToList();
                var toDelete = await _context.OpportunityStages
                    .Where(s => !incomingIds.Contains(s.Id))
                    .ToListAsync();

                if (toDelete.Any()) _context.OpportunityStages.RemoveRange(toDelete);

                foreach (var item in stages)
                {
                    if (item.Id > 0)
                    {
                        var stage = await _context.OpportunityStages.FindAsync(item.Id);
                        if (stage != null)
                        {
                            stage.Name = item.Name;
                            stage.Color = item.Color;
                            stage.SortOrder = item.SortOrder;
                            _context.Update(stage);
                        }
                    }
                    else
                    {
                        var newStage = new OpportunityStage
                        {
                            Name = item.Name,
                            Color = item.Color,
                            SortOrder = item.SortOrder
                        };
                        _context.Add(newStage);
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

        [HttpPost]
        public async Task<IActionResult> UpdateStage(int id, int stageId)
        {
            try
            {
                var opportunity = await _context.Opportunities.FindAsync(id);
                if (opportunity == null) return Json(new { success = false, message = "Không tìm thấy dữ liệu" });

                opportunity.StageId = stageId;
                _context.Update(opportunity);
                await _context.SaveChangesAsync();

                return Json(new { success = true });
            }
            catch (Exception ex)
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