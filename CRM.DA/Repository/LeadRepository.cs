using CRM.DA.EfCore;
using CRM.DA.IRepository;
using CRM.Domain.Entity;
using CRM.Domain.Entity.Enums;
using CRM.Model;
using Microsoft.EntityFrameworkCore;

namespace CRM.DA.Repository
{
    public class LeadRepository : ILeadRepository
    {
        private readonly CrmContext _context;

        public LeadRepository(CrmContext context)
        {
            _context = context;
        }

        public async Task<List<Lead>> GetLeadCountByStatusAsync(SourceType sourceType, CancellationToken cancellationToken)
        {
            return await _context.Leads.AsNoTracking().Where(x => x.Source == sourceType).ToListAsync(cancellationToken);
        }

        public async Task AddLeadAsync(Lead lead, CancellationToken cancellationToken)
        {
            await _context.Leads.AddAsync(lead, cancellationToken);
        }

        public async Task UpdateLeadAsync(Lead lead, CancellationToken cancellationToken)
        {
            _context.Leads.Update(lead);
        }

        public async Task<List<ActionHistory>> GetLeadStatusReportAsync(CancellationToken cancellationToken)
        {
            return await _context.ActionHistories.AsNoTracking().Include(x => x.Lead).ToListAsync(cancellationToken);
        }

        public async Task<Lead> GetLeadByIdAsync(int leadId, CancellationToken cancellationToken)
        {
            return await _context.Leads.FindAsync(leadId, cancellationToken);
        }
    }
}
