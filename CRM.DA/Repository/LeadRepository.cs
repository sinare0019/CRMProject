using CRM.DA.EfCore;
using CRM.DA.IRepository;
using CRM.Domain.Entity;
using CRM.Domain.Entity.Enums;
using CRM.Model;
using CRM.Model.History;
using CRM.Model.Lead;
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

        public async Task<List<LeadStatusSummaryDto>> GetLeadCountByStatusAsync(SourceType sourceType, CancellationToken cancellationToken)
        {
            var counts = await _context.Leads
                .AsNoTracking()
                .Where(x=>x.Source == sourceType)
                .GroupBy(l => l.Status) 
                .Select(g => new LeadStatusSummaryDto
                {
                    Status = g.Key, 
                    Count = g.Count()
                })
                .ToListAsync();

            return counts;
        }

        public async Task<Result<bool>> AddLeadAsync(Lead lead, CancellationToken cancellationToken)
        {
            try
            {
                await _context.Leads.AddAsync(lead, cancellationToken);
                return new Result<bool> { Data = true, IsSuccess = true, Message = "عملیات با موفقیت انجام شد" };
            }
            catch (Exception)
            {
                return new Result<bool> { Data = false, IsSuccess = false, Message = "خطا سمت سرور" };
            }
        }

        public async Task<Result<bool>> UpdateLeadAsync(Lead lead, CancellationToken cancellationToken)
        {
            try
            {
                _context.Leads.Update(lead);
                return new Result<bool> { Data = true, IsSuccess = true, Message = "عملیات با موفقیت انجام شد" };
            }
            catch (Exception)
            {
                return new Result<bool> { Data = false, IsSuccess = false, Message = "خطا سمت سرور" };
            }
        }

        public async Task<List<ActionHistoryDto>> GetLeadStatusReportAsync(CancellationToken cancellationToken)
        {
            var historyList = await _context.ActionHistories
                .AsNoTracking()
                .Include(h => h.Lead)
                .Select(h => new ActionHistoryDto
                {
                    Id = h.Id,
                    LeadId = h.LeadId,
                    OldStatus = h.OldStatus,
                    NewStatus = h.NewStatus,
                    CreateDate = h.CreateDate,
                    LeadEmail = h.Lead.Email,
                    LeadName = h.Lead.Name,
                    LeadMobileNumber = h.Lead.MobileNumber,
                })
                .OrderBy(h => h.LeadId) 
                .ThenBy(h => h.CreateDate)
                .ToListAsync(cancellationToken);

            return historyList;
        }

        public async Task<Lead> GetLeadByIdAsync(int leadId, CancellationToken cancellationToken)
        {
            var result = await _context.Leads.FindAsync(leadId, cancellationToken);
            return result;
        }
    }
}
