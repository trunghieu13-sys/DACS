namespace CRM.Models
{
    public class Interaction
    {
        public int Id { get; set; }
        public string Content { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public string StaffName { get; set; } = "Admin";

        // Khóa ngoại
        public int CustomerId { get; set; }

        // Navigation property (giúp kết nối 2 bảng)
        public virtual Customer Customer { get; set; }
        public string RoleDisplay { get; set; }
    }
    
}