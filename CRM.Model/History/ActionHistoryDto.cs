
using CRM.Domain.Entity.Enums;

namespace CRM.Model.History
{
    public class ActionHistoryDto
    {
        public long Id { get; set; }        
        public CurrentStatus OldStatus { get; set; }        
        public CurrentStatus NewStatus { get; set; } 
        public DateTime CreateDate { get; set; }
        public DateTime UpdateDate { get; set; }
        public int LeadId { get; set; }
        public string LeadName { get; set; }
        public string LeadEmail { get; set; }
        public string LeadMobileNumber { get; set; }
    }
}
