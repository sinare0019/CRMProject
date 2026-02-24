using CRM.Domain.Entity;
using CRM.Model;

namespace CRM.DA.IRepository
{
    public interface IActionHistoryRepository
    {
        Task<Result<bool>> AddHistoryEntryAsync(ActionHistory historyEntry, CancellationToken cancellationToken);
    }
}
