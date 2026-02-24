using CRM.DA.EfCore;
using CRM.DA.IRepository;
using CRM.Domain.Entity;
using CRM.Model;

namespace CRM.DA.Repository
{
    public class ActionHistoryRepository : IActionHistoryRepository
    {
        private readonly CrmContext _context;

        public ActionHistoryRepository(CrmContext context)
        {
            _context = context;
        }

        public async Task<Result<bool>> AddHistoryEntryAsync(ActionHistory historyEntry, CancellationToken cancellationToken)
        {
            try
            {
                await _context.ActionHistories.AddAsync(historyEntry, cancellationToken);
                await _context.SaveChangesAsync(cancellationToken);
                return new Result<bool> { Data = true, IsSuccess = true, Message = "عملیات با موفقیت انجام شد" };
            }
            catch (Exception)
            {
                return new Result<bool> { Data = false, IsSuccess = false, Message = "خطا سمت سرور" };
            }
        }
    }
}