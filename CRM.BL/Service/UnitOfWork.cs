using CRM.DA.EfCore;
using CRM.DA.IRepository;

namespace CRM.BL.Service
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly CrmContext _context;

        public UnitOfWork(CrmContext context)
        {
            _context = context;
        }

        public void Dispose()
        {
            throw new NotImplementedException();
        }

        public async Task SaveChangesAsync(CancellationToken cancellationToken)
        {
            await _context.SaveChangesAsync(cancellationToken);
        }

    }
}
