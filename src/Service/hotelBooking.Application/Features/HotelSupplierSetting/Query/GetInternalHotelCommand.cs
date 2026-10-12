using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.TravelPrologue;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace hotelBooking.Application.Features.HotelSupplierSetting.Query
{
    public class GetInternalHotelCommand : IRequest<ResponseModel<List<InternalHotels>>>
    {
        public string HotelSupplierSettingsId { get; set; } = string.Empty;
    }
    public class GetInternalHotelCommandHandler : IRequestHandler<GetInternalHotelCommand, ResponseModel<List<InternalHotels>>>
    {
        private readonly IRepositoryManager _repositoryManager;
        public GetInternalHotelCommandHandler(IRepositoryManager repositoryManager)
        {
            _repositoryManager = repositoryManager;
        }
        public async Task<ResponseModel<List<InternalHotels>>> Handle(GetInternalHotelCommand request, CancellationToken cancellationToken)
        {
            Guid.TryParse(request.HotelSupplierSettingsId, out Guid hotelSupplierSettingsId);
            var data = _repositoryManager.internalHotelRepository.FindByCondition(a => 
            a.HotelSupplierSettingsId == hotelSupplierSettingsId
            && a.IsDeleted == false

            , true);

            return new ResponseModel<List<InternalHotels>>
            {
                Succeeded = true,
                Message = "Internal Hotel List",
                Data = await data.ToListAsync()
            };
        }
    }
}
