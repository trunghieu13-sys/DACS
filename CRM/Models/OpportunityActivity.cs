namespace CRM.Models
{
    public class OpportunityActivity
    {
        public int Id { get; set; }
        public string Content { get; set; } // Nội dung: Gọi điện tư vấn, Gửi báo giá...
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public DateTime? Deadline { get; set; }

        // Liên kết với Cơ hội
        public int OpportunityId { get; set; }
        public virtual Opportunity Opportunity { get; set; }

        // Liên kết với Cột Kanban
        public int CategoryId { get; set; }
        public virtual ActivityCategory Category { get; set; }
    }
}
