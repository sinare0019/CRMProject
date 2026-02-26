using CRM.Domain.Entity;

namespace CRM.DA.IRepository
{
    public interface IActionHistoryRepository
    {
        Task AddHistoryEntryAsync(ActionHistory historyEntry, CancellationToken cancellationToken);
    }
}
