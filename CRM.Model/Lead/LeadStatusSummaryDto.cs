using CRM.Domain.Entity.Enums;

namespace CRM.Model.Lead
{
    public class LeadStatusSummaryDto
    {
        public CurrentStatus Status { get; set; }
        public int Count { get; set; }
    }
}
