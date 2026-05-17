using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema; // Thêm thư viện này để dùng ForeignKey

namespace CRM.Models
{
    public class Customer
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Tên không được để trống")]
        [Display(Name = "Họ và Tên")]
        public string Name { get; set; }

        [EmailAddress(ErrorMessage = "Email không hợp lệ")]
        public string Email { get; set; }

        [Phone(ErrorMessage = "Số điện thoại không hợp lệ")]
        [Display(Name = "Số điện thoại")]
        public string Phone { get; set; }
        [Display(Name = "Ngày sinh")]
        [DataType(DataType.Date)]
        public DateTime? DateOfBirth { get; set; }

        [Display(Name = "Công ty")]
        public string Company { get; set; }
        [Display(Name = "Nguồn khách hàng")]
        public string? Source { get; set; }

        [Display(Name = "Ngày tạo")]
        public DateTime CreatedDate { get; set; } = DateTime.Now;

        // ĐỔI TÊN TẠI ĐÂY: Từ SupportStaffId thành StaffId để khớp với Controller
        [Display(Name = "Nhân viên phụ trách")]
        public string? StaffId { get; set; }

        // Thiết lập mối quan hệ với bảng User của Identity
        [ForeignKey("StaffId")]
        public virtual IdentityUser? Staff { get; set; }

        public virtual ICollection<Interaction> Interactions { get; set; } = new List<Interaction>();
    }
}