
using System.ComponentModel.DataAnnotations;

namespace CRM.Domain.Entity.Enums
{
    public enum SourceType
    {
        [Display(Name = "MobileApp")]
        MobileApp = 1,
        [Display(Name = "GoogleAds")]
        GoogleAds = 2
    }
}
