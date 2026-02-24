using CRM.Domain.Entity.Enums;
using CRM.Model;
using CRM.Model.History;
using CRM.Model.Lead;

namespace CRM.BL.IService
{
    public interface ILeadService
    {
        Task<List<LeadStatusSummaryDto>> GetLeadCountByStatusAsync(SourceType sourceType, CancellationToken cancellationToken);
        Task<Result<bool>> CreateNewLeadAsync(CreateLeadRequestDto model, CancellationToken cancellationToken);
        Task<Result<bool>> UpdateLeadStatusAsync(int leadId, CurrentStatus newStatus, CancellationToken cancellationToken);
        Task<List<ActionHistoryDto>> GetLeadStatusReportAsync(CancellationToken cancellationToken);
    }
}
