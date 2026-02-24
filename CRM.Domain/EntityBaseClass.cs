
namespace CRM.Domain
{
    public class EntityBaseClass
    {
        public DateTime CreateDate { get; set; } = DateTime.UtcNow;
        public DateTime UpdateDate { get; set; } = DateTime.UtcNow;
        public bool IsDelete { get; set; } = false;
    }
}
