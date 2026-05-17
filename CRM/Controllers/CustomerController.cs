using CRM.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace CRM.Controllers
{
    [Authorize]
    public class CustomerController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public CustomerController(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: Customer - Tích hợp Phân quyền và Tìm kiếm
        public async Task<IActionResult> Index(string searchString)
        {
            var currentUserId = _userManager.GetUserId(User);
            var query = _context.Customers.AsQueryable();

            // 1. Phân quyền: Staff chỉ thấy khách của mình, Admin thấy tất cả
            if (!User.IsInRole("Admin"))
            {
                query = query.Where(c => c.StaffId == currentUserId);
            }

            // 2. Tìm kiếm (Nếu có)
            if (!string.IsNullOrEmpty(searchString))
            {
                searchString = searchString.ToLower();
                query = query.Where(s => s.Name.ToLower().Contains(searchString)
                                      || s.Email.ToLower().Contains(searchString)
                                      || s.Phone.Contains(searchString));
            }

            ViewData["CurrentFilter"] = searchString;
            // Nạp thêm thông tin Staff để hiển thị tên người phụ trách ở trang danh sách
            return View(await query.Include(c => c.Staff).ToListAsync());
        }

        // GET: Customer/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var customer = await _context.Customers
                .Include(c => c.Interactions)
                .Include(c => c.Staff)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (customer == null) return NotFound();

            return View(customer);
        }

        // GET: Customer/Create
        public IActionResult Create()
        {
            PopulateStaffList();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        // BỔ SUNG StaffId vào Bind để Admin có thể gán nhân viên từ dropdown
        public async Task<IActionResult> Create([Bind("Id,Name,Email,Phone,Company,StaffId,Source,DateOfBirth")] Customer customer)
        {
            if (ModelState.IsValid)
            {
                // LOGIC THÔNG MINH: 
                // Nếu StaffId trống (do Staff tạo) -> Gán cho chính họ 
                // Nếu StaffId đã có (do Admin chọn từ dropdown) -> Giữ nguyên
                if (string.IsNullOrEmpty(customer.StaffId))
                {
                    customer.StaffId = _userManager.GetUserId(User);
                }

                _context.Add(customer);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            PopulateStaffList(customer.StaffId);
            return View(customer);
        }

        // GET: Customer/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var customer = await _context.Customers.FindAsync(id);
            if (customer == null) return NotFound();

            // Bảo mật: Nhân viên không được sửa khách của người khác (trừ Admin)
            if (!User.IsInRole("Admin") && customer.StaffId != _userManager.GetUserId(User))
            {
                return Forbid();
            }

            PopulateStaffList(customer.StaffId);
            return View(customer);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Email,Phone,Company,StaffId,CreatedDate,Source,DateOfBirth")] Customer customer)
        {
            if (id != customer.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(customer);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CustomerExists(customer.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            PopulateStaffList(customer.StaffId);
            return View(customer);
        }

        // --- CÁC HÀM DELETE VÀ PHỤ TRỢ GIỮ NGUYÊN (VÌ ĐÃ CHUẨN) ---

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var customer = await _context.Customers.Include(c => c.Staff).FirstOrDefaultAsync(m => m.Id == id);
            if (customer == null) return NotFound();
            return View(customer);
        }

        [HttpPost, ActionName("Delete")]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var customer = await _context.Customers.FindAsync(id);
            if (customer != null)
            {
                _context.Customers.Remove(customer);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        private void PopulateStaffList(object selectedStaff = null)
        {
            var staffList = _userManager.Users.Select(u => new { Id = u.Id, Email = u.Email }).ToList();
            ViewBag.StaffList = new SelectList(staffList, "Id", "Email", selectedStaff);
        }

        private bool CustomerExists(int id)
        {
            return _context.Customers.Any(e => e.Id == id);
        }

        [HttpPost]
        public async Task<JsonResult> SaveInteraction(int customerId, string content)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(content))
                    return Json(new { success = false, message = "Nội dung không được để trống" });

                var user = await _userManager.GetUserAsync(User);
                if (user == null) return Json(new { success = false, message = "Hết phiên làm việc" });

                var roles = await _userManager.GetRolesAsync(user);
                var roleName = roles.FirstOrDefault() ?? "Staff";

                var interaction = new Interaction
                {
                    CustomerId = customerId,
                    Content = content,
                    CreatedDate = DateTime.Now,
                    StaffName = user.Email,
                    RoleDisplay = roleName == "Admin" ? "Quản trị viên" : "Nhân viên"
                };

                _context.Interactions.Add(interaction);
                await _context.SaveChangesAsync();

                return Json(new { success = true, userName = user.Email, role = interaction.RoleDisplay });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }
        public async Task<IActionResult> Birthdays()
        {
            var today = DateTime.Today;

            // Lấy danh sách khách hàng có sinh nhật trong tháng này
            var customers = await _context.Customers
                .Where(c => c.DateOfBirth.HasValue && c.DateOfBirth.Value.Month == today.Month)
                .OrderBy(c => c.DateOfBirth.Value.Day)
                .ToListAsync();

            return View(customers);
        }

    }
}