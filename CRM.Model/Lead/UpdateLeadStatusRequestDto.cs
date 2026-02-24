
using CRM.Domain.Entity.Enums;

namespace CRM.Model.Lead
{
    public class UpdateLeadStatusRequestDto
    {
        public int LeadId { get; set; }
        public CurrentStatus NewStatus { get; set; }

    }
}
