using CRM.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MailKit.Net.Smtp;
using MimeKit;
namespace CRM.Controllers
{
    public class MarketingController : Controller
    {
        private readonly ApplicationDbContext _context;

        public MarketingController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Trang danh sách khách hàng để làm Marketing
        public async Task<IActionResult> Index(string searchTerm)
        {
            var customers = from c in _context.Customers select c;

            // Xử lý tìm kiếm nếu có nhập tên hoặc email
            if (!string.IsNullOrEmpty(searchTerm))
            {
                customers = customers.Where(c => c.Name.Contains(searchTerm) || c.Email.Contains(searchTerm));
            }

            ViewData["CurrentFilter"] = searchTerm;
            return View(await customers.ToListAsync());
        }
        [HttpPost]
        public async Task<IActionResult> SendBulkEmail(List<string> ToEmails, string Subject, string Body, string ImageUrl)
        {
            try
            {
                foreach (var email in ToEmails)
                {
                    var message = new MimeMessage();
                    message.From.Add(new MailboxAddress("Hệ thống CRM", "email-cua-ban@gmail.com"));
                    message.To.Add(new MailboxAddress("", email));
                    message.Subject = Subject;

                    var bodyBuilder = new BodyBuilder { HtmlBody = $"<h3>{Subject}</h3><p>{Body}</p>" };
                    if (!string.IsNullOrEmpty(ImageUrl))
                    {
                        bodyBuilder.HtmlBody += $"<br/><img src='{ImageUrl}' style='width:100%; max-width:600px;' />";
                    }
                    message.Body = bodyBuilder.ToMessageBody();

                    using (var client = new SmtpClient())
                    {
                        // Cấu hình SMTP (Ví dụ dùng Gmail)
                        // Lưu ý: Phải bật "App Password" trong Google Account nếu dùng Gmail
                        await client.ConnectAsync("smtp.gmail.com", 587, MailKit.Security.SecureSocketOptions.StartTls);
                        await client.AuthenticateAsync("hieudznhucho2004@gmail.com", "ltqp gfbe nbus dznc");
                        await client.SendAsync(message);
                        await client.DisconnectAsync(true);
                    }
                }
                return Json(new { message = $"Đã gửi thành công tới {ToEmails.Count} khách hàng!" });
            }
            catch (Exception ex)
            {
                return Json(new { message = "Lỗi gửi mail: " + ex.Message });
            }
        }
    }
}