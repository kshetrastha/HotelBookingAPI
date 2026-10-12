using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using MediatR;

namespace hotelBooking.Application.Features.HotelSupplierSetting.Command
{
    public class ChangeInternalHotelStatusCommand : IRequest<ResponseModel<string>>
    {
        public Guid Id { get; set; }
        public bool IsActive { get; set; }
        public bool IsDeleted { get; set; }
    }
    public class ChangeInternalHotelStatusCommandHandler : IRequestHandler<ChangeInternalHotelStatusCommand, ResponseModel<string>>
    {
        private readonly IRepositoryManager _repositoryManager;
        public ChangeInternalHotelStatusCommandHandler(IRepositoryManager repositoryManager)
        {
            _repositoryManager = repositoryManager;
        }
        public async Task<ResponseModel<string>> Handle(ChangeInternalHotelStatusCommand request, CancellationToken cancellationToken)
        {
            var entity = _repositoryManager.internalHotelRepository.FindById(request.Id);
            if (entity != null)
            {
                entity.IsActive = request.IsActive;
                entity.IsDeleted = request.IsDeleted;
                await _repositoryManager.internalHotelRepository.UpdateAsync(entity);
                await _repositoryManager.SaveAsync();
            }

            return new ResponseModel<string>
            {
                Succeeded = true,
                Message = request.IsDeleted ? "Hotel Deleted Successfully" : "Hotel Status Changed Successfully",
            };
        }
    }
}
