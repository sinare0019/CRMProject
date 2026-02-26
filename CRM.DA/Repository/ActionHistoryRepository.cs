using CRM.DA.EfCore;
using CRM.DA.IRepository;
using CRM.Domain.Entity;

namespace CRM.DA.Repository
{
    public class ActionHistoryRepository : IActionHistoryRepository
    {
        private readonly CrmContext _context;

        public ActionHistoryRepository(CrmContext context)
        {
            _context = context;
        }

        public async Task AddHistoryEntryAsync(ActionHistory historyEntry, CancellationToken cancellationToken)
        {
            await _context.ActionHistories.AddAsync(historyEntry, cancellationToken);
        }
    }
}