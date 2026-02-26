
using System.ComponentModel.DataAnnotations;

namespace CRM.Domain.Entity.Enums
{
    public enum CurrentStatus
    {
        [Display(Name = "NewLead")]
        newLead = 1,
        [Display(Name = "CallLead")]
        callLead = 2,
        [Display(Name = "RegisterLead")]
        registerLead = 3,
        [Display(Name = "Lost")]
        Lost = 4,
        [Display(Name = "Converted")]
        Converted = 5
    }
}
