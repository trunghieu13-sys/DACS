namespace CRM.Models
{
    public class OpportunityStage
    {
        public int Id { get; set; }
        public string Name { get; set; }        // Tên bước (Mới, Quan tâm, Đã ký...)
        public string Color { get; set; }       // Mã màu đại diện
        public int SortOrder { get; set; }      // Thứ tự ưu tiên để xếp cột từ trái qua phải
    }
}