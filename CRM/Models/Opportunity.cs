using System.ComponentModel.DataAnnotations;

namespace CRM.Models
{
    public class Opportunity
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public decimal Value { get; set; }
        public DateTime ExpectedCloseDate { get; set; }

        // 1. XÓA dòng: public string Status { get; set; }

        // 2. THÊM dòng này để lưu ID của giai đoạn
        public int? StageId { get; set; }

        // 3. THÊM liên kết (Navigation Property) để lấy tên/màu từ bảng Stage
        public virtual OpportunityStage? Stage { get; set; }

        public int CustomerId { get; set; }
        public virtual Customer? Customer { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public string? StaffId { get; set; }    
        public virtual Microsoft.AspNetCore.Identity.IdentityUser? Staff { get; set; }
        public virtual ICollection<OpportunityActivity> Activities { get; set; } = new List<OpportunityActivity>();
    }
}