namespace CRM.Models
{
    public class ActivityCategory
    {
        public int Id { get; set; }
        public string Name { get; set; } // VD: Cần làm, Đang thực hiện, Hoàn thành
        public int SortOrder { get; set; }
        public string Color { get; set; } // Màu sắc của cột
        public virtual ICollection<OpportunityActivity> Activities { get; set; }
    }
}
