
using CRM.Domain.Entity.Enums;

namespace CRM.Domain.Entity
{
    public class Lead : EntityBaseClass
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string MobileNumber { get; set; }
        public SourceType Source { get; set; }
        public CurrentStatus Status { get; set; }
        public ICollection<ActionHistory> History { get; set; }
    }

}

