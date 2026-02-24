using AutoMapper;
using CRM.BL.IService;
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

        public async Task<Result<bool>> CreateNewLeadAsync(CreateLeadRequestDto command, CancellationToken cancellationToken)
        {
            var lead = _mapper.Map<Lead>(command);
            lead.Status = CurrentStatus.newLead;
            var leadResult = await _leadRepository.AddLeadAsync(lead, cancellationToken);

            var historyRecord = new ActionHistory
            {
                LeadId = lead.Id,
                OldStatus = 0,
                NewStatus = lead.Status,
            };
            var historyResult = await _actionHistoryRepository.AddHistoryEntryAsync(historyRecord, cancellationToken);

            if (!leadResult.IsSuccess || !historyResult.IsSuccess)
                return leadResult;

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

        public async Task<List<LeadStatusSummaryDto>> GetLeadCountByStatusAsync(SourceType sourceType, CancellationToken cancellationToken)
        {
            var reportData = await _leadRepository.GetLeadCountByStatusAsync(sourceType, cancellationToken);
            return reportData;
        }

        public async Task<Result<bool>> UpdateLeadStatusAsync(int leadId, CurrentStatus newStatus, CancellationToken cancellationToken)
        {
            var lead = await _leadRepository.GetLeadByIdAsync(leadId, cancellationToken);
            if (lead == null) throw new KeyNotFoundException($"Lead {leadId} not found.");

            if (lead.Status == newStatus)
                return new Result<bool> { Data = true, IsSuccess = true };

            var oldStatus = lead.Status;
            lead.Status = newStatus;
            var leadResult = await _leadRepository.UpdateLeadAsync(lead, cancellationToken);

            var historyRecord = new ActionHistory
            {
                LeadId = leadId,
                OldStatus = oldStatus,
                NewStatus = newStatus,
            };
            var historyResult = await _actionHistoryRepository.AddHistoryEntryAsync(historyRecord, cancellationToken);

            if (!leadResult.IsSuccess || !historyResult.IsSuccess)
                return leadResult;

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
            return await _leadRepository.GetLeadStatusReportAsync(cancellationToken);
        }
    }
}
