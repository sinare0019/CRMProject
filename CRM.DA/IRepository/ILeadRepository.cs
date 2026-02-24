using CRM.Domain.Entity;
using CRM.Domain.Entity.Enums;
using CRM.Model;
using CRM.Model.History;
using CRM.Model.Lead;

namespace CRM.DA.IRepository
{
    public interface ILeadRepository
    {
        Task<Lead> GetLeadByIdAsync(int leadId, CancellationToken cancellationToken);
        Task<List<LeadStatusSummaryDto>> GetLeadCountByStatusAsync(SourceType SourceType, CancellationToken cancellationToken);
        Task<Result<bool>> AddLeadAsync(Lead lead, CancellationToken cancellationToken);
        Task<Result<bool>> UpdateLeadAsync(Lead lead, CancellationToken cancellationToken);
        Task<List<ActionHistoryDto>> GetLeadStatusReportAsync(CancellationToken cancellationToken);
    }
}
