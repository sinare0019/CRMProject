
using CRM.Domain.Entity.Enums;

namespace CRM.Model.History
{
    public class ActionHistoryDto
    {
        public long Id { get; set; }        
        public string OldStatus { get; set; }        
        public string NewStatus { get; set; } 
        public DateTime CreateDate { get; set; }
        public int LeadId { get; set; }
        public string LeadName { get; set; }
        public string LeadEmail { get; set; }
        public string LeadMobileNumber { get; set; }
    }
}
