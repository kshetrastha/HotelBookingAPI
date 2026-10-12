using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.TravelPrologue;
using hotelBooking.Shared.TravelPrologueModel;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hotelBooking.Application.Features.TravelPrologue.Command
{
    public class AddInternalHotelCommand : InternalHotelListModel, IRequest<ResponseModel<string>>
    {

    }
    public class AddInternalHotelCommandHandler : IRequestHandler<AddInternalHotelCommand, ResponseModel<string>>
    {
        private readonly IRepositoryManager _repositoryManager;

        public AddInternalHotelCommandHandler(IRepositoryManager repositoryManager)
        {
            _repositoryManager = repositoryManager;
        }

        public  async Task<ResponseModel<string>> Handle(AddInternalHotelCommand request, CancellationToken cancellationToken)
        {
            var data = request.InternalHotels.Select(x => new InternalHotels
            {
                HotelName = x.HotelName,
                TpHotelId = x.TpHotelId,
                HotelBedId = x.HotelBedId,
                HotelSupplierSettingsId = request.HotelSupplierSettingsId
            }).ToList();
            await _repositoryManager.internalHotelRepository.AddRangeAsync(data);
            await _repositoryManager.SaveAsync();
            return new ResponseModel<string>
            {
                Data = "Internal Hotels Added Successfully",
                Succeeded = true,
                Errors = null,
                Message = "Internal Hotels Added Successfully"
            };
        }
    }
}
