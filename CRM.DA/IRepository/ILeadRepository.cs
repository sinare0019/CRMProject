using CRM.Domain.Entity;
using CRM.Domain.Entity.Enums;
using CRM.Model;

namespace CRM.DA.IRepository
{
    public interface ILeadRepository
    {
        Task<Lead> GetLeadByIdAsync(int leadId, CancellationToken cancellationToken);
        Task<List<Lead>> GetLeadCountByStatusAsync(SourceType SourceType, CancellationToken cancellationToken);
        Task AddLeadAsync(Lead lead, CancellationToken cancellationToken);
        Task UpdateLeadAsync(Lead lead, CancellationToken cancellationToken);
        Task<List<ActionHistory>> GetLeadStatusReportAsync(CancellationToken cancellationToken);
    }
}
