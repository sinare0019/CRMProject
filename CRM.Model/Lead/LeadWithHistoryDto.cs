using CRM.Domain.Entity.Enums;
using CRM.Model.History;
namespace CRM.Model.Lead
{
    public class LeadWithHistoryDto
    {
        public int LeadId { get; set; }             
        public string Name { get; set; }            
        public string Email { get; set; }         
        public CurrentStatus Status { get; set; }     
        public List<ActionHistoryDto> History { get; set; }
    }
}
