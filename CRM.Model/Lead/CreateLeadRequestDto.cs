
using CRM.Domain.Entity.Enums;
using System.ComponentModel.DataAnnotations;

namespace CRM.Model.Lead
{
    public class CreateLeadRequestDto
    {
        [StringLength(255)]
        public string Name { get; set; }
        [EmailAddress(ErrorMessage = "فرمت ایمیل نامعتبر است.")] // بررسی فرمت
        [StringLength(255)]
        public string Email { get; set; }
        [RegularExpression(@"^09\d{9}$", ErrorMessage = "شماره موبایل باید ۱۱ رقم و با ۰۹ شروع شود.")]
        public string MobileNumber { get; set; }
        public SourceType Source { get; set; }
    }
}
