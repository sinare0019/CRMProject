using AutoMapper;
using CRM.BL.IService;
using CRM.Common.Extensions;
using CRM.DA.IRepository;
using CRM.Domain.Entity;
using CRM.Domain.Entity.Enums;
using CRM.Model;
using CRM.Model.History;
using CRM.Model.Lead;

namespace CRM.BL.Service
{
    public class LeadService : ILeadService
    {
        private readonly ILeadRepository _leadRepository;
        private readonly IActionHistoryRepository _actionHistoryRepository;
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;
        public LeadService(ILeadRepository leadRepository,
            IActionHistoryRepository actionHistoryRepository,
            IMapper mapper,
            IUnitOfWork unitOfWork)
        {
            _leadRepository = leadRepository;
            _actionHistoryRepository = actionHistoryRepository;
            _mapper = mapper;
            _unitOfWork = unitOfWork;
        }

        public async Task<List<LeadStatusSummaryDto>> GetLeadCountByStatusAsync(SourceType sourceType, CancellationToken cancellationToken)
        {
            var reportData = await _leadRepository.GetLeadCountByStatusAsync(sourceType, cancellationToken);
            var counts = reportData
                .GroupBy(l => l.Status)
                .Select(g => new LeadStatusSummaryDto
                {
                    Status = g.Key,
                    Count = g.Count()
                }).ToList();
            return counts;
        }

        public async Task<Result<bool>> CreateNewLeadAsync(CreateLeadRequestDto command, CancellationToken cancellationToken)
        {
            var lead = _mapper.Map<Lead>(command);
            lead.Status = CurrentStatus.newLead;
            await _leadRepository.AddLeadAsync(lead, cancellationToken);

            var historyRecord = new ActionHistory
            {
                Lead = lead,
                OldStatus = 0,
                NewStatus = lead.Status,
            };
            await _actionHistoryRepository.AddHistoryEntryAsync(historyRecord, cancellationToken);

            try
            {
                await _unitOfWork.SaveChangesAsync(cancellationToken);
                return new Result<bool> { Data = true, IsSuccess = true, Message = "تغییرات با موفقیت انجام شد." };
            }
            catch (Exception)
            {
                return new Result<bool> { Data = false, IsSuccess = false, Message = "خطا در ثبت نهایی اطلاعات" };
            }
        }

        public async Task<Result<bool>> UpdateLeadStatusAsync(int leadId, CurrentStatus newStatus, CancellationToken cancellationToken)
        {
            var lead = await _leadRepository.GetLeadByIdAsync(leadId, cancellationToken);
            if (lead == null) throw new KeyNotFoundException($"Lead {leadId} not found.");

            if (lead.Status == newStatus)
                return new Result<bool> { Data = true, IsSuccess = true };

            var oldStatus = lead.Status;
            lead.Status = newStatus;
            await _leadRepository.UpdateLeadAsync(lead, cancellationToken);

            var historyRecord = new ActionHistory
            {
                LeadId = leadId,
                OldStatus = oldStatus,
                NewStatus = newStatus,
            };
            await _actionHistoryRepository.AddHistoryEntryAsync(historyRecord, cancellationToken);


            try
            {
                await _unitOfWork.SaveChangesAsync(cancellationToken);
                return new Result<bool> { Data = true, IsSuccess = true, Message = "تغییرات با موفقیت انجام شد." };
            }
            catch (Exception)
            {
                return new Result<bool> { Data = false, IsSuccess = false, Message = "خطا در ثبت نهایی اطلاعات" };
            }
        }

        public async Task<List<ActionHistoryDto>> GetLeadStatusReportAsync(CancellationToken cancellationToken = default)
        {
            var actionHistory = await _leadRepository.GetLeadStatusReportAsync(cancellationToken);
            var result = actionHistory
                .Select(h => new ActionHistoryDto
                {
                    Id = h.Id,
                    LeadId = h.LeadId,
                    OldStatus = h.OldStatus.GetDisplayName(),
                    NewStatus = h.NewStatus.GetDisplayName(),
                    CreateDate = h.CreateDate,
                    LeadEmail = h.Lead.Email,
                    LeadName = h.Lead.Name,
                    LeadMobileNumber = h.Lead.MobileNumber,
                })
                .OrderBy(h => h.LeadId)
                .ThenBy(h => h.CreateDate)
                .ToList();

            return result;
        }
    }
}
