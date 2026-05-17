using CRM.Models;
using CRM.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using Dapper;
using System.Data;

namespace CRM.Controllers
{
    public class ChatAIController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly GroqAIService _aiService;
        private readonly UserManager<IdentityUser> _userManager;

        public ChatAIController(ApplicationDbContext context, GroqAIService aiService, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _aiService = aiService;
            _userManager = userManager;
        }

        [HttpPost]
        public async Task<IActionResult> AskAI(string question, string pageContext)
        {
            if (string.IsNullOrEmpty(question)) return Json(new { answer = "Chào bạn, tôi có thể giúp gì cho bạn?" });

            // PROMPT mới: Chỉ tập trung vào những gì đang có trên màn hình
            string systemPrompt = $@"Bạn là trợ lý thông minh cho hệ thống CRM. 
    Nhiệm vụ của bạn là hỗ trợ nhân viên dựa trên những gì họ đang nhìn thấy.
    
    ĐÂY LÀ DỮ LIỆU ĐANG HIỂN THỊ TRÊN MÀN HÌNH CỦA NGƯỜI DÙNG:
    ---
    {pageContext}
    ---
    
    Quy tắc trả lời:
    1. Chỉ trả lời dựa trên thông tin được cung cấp ở trên.
    2. Nếu thông tin không có trên màn hình, hãy lịch sự báo rằng bạn không thấy thông tin đó ở trang hiện tại.
    3. Trả lời ngắn gọn, thân thiện bằng tiếng Việt.";

            // Gọi AI và lấy câu trả lời trực tiếp
            string finalAnswer = await _aiService.CallGroq(systemPrompt, question);

            return Json(new { answer = finalAnswer });
        }
    }
}