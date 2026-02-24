using AutoMapper;
using CRM.Domain.Entity;
using CRM.Model.Lead;

namespace CRM.BL.Mapping
{
    public class LeadMapping: Profile
    {
        public LeadMapping()
        {
            CreateMap<CreateLeadRequestDto, Lead>();
        }
    }
}
