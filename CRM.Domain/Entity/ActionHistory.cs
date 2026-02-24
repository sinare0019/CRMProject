
using CRM.Domain.Entity.Enums;

namespace CRM.Domain.Entity
{
    public class ActionHistory: EntityBaseClass
    {
        public long Id { get; set; }
        public int LeadId { get; set; } 
        public CurrentStatus OldStatus { get; set; }
        public CurrentStatus NewStatus { get; set; }
        public Lead Lead { get; set; }
    }
}
