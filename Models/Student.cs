using System.ComponentModel.DataAnnotations;

namespace Lab7.Models
{
    public class Student
    {
        public int Id { get; set; }
        
        [Required(ErrorMessage = "Tên học sinh là bắt buộc")]
        [StringLength(100, ErrorMessage = "Tên không được quá 100 ký tự")]
        public string Name { get; set; } = string.Empty;
        
        [Required(ErrorMessage = "Tuổi là bắt buộc")]
        [Range(1, 100, ErrorMessage = "Tuổi phải từ 1 đến 100")]
        public int Age { get; set; }
        
        [Required(ErrorMessage = "Email là bắt buộc")]
        [EmailAddress(ErrorMessage = "Email không hợp lệ")]
        public string Email { get; set; } = string.Empty;
        
        [Required(ErrorMessage = "Lớp là bắt buộc")]
        public string Class { get; set; } = string.Empty;
        
        public DateTime CreatedDate { get; set; } = DateTime.Now;
    }
}
