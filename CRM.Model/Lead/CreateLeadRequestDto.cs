
using CRM.Domain.Entity.Enums;
using System.ComponentModel.DataAnnotations;

namespace CRM.Model.Lead
{
    public class CreateLeadRequestDto
    {
        public string Name { get; set; }
        public string Email { get; set; }
        [MaxLength(11)]
        public string MobileNumber { get; set; }
        public SourceType Source { get; set; }
    }
}
