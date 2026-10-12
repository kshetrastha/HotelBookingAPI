using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Shared.settings;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hotelBooking.Application.Features.HotelSupplierSetting.Query
{
    public class GetByIdQuery : IRequest<ResponseModel<HotelSupplierSettingDto>>
    {
        public Guid Id { get; set; }
    }
    public class GetByIdQueryHandler : IRequestHandler<GetByIdQuery, ResponseModel<HotelSupplierSettingDto>>
    {
        private readonly IRepositoryManager _repo;

        public GetByIdQueryHandler(IRepositoryManager repo)
        {
            _repo = repo;
        }

        public async Task<ResponseModel<HotelSupplierSettingDto>> Handle(GetByIdQuery request, CancellationToken cancellationToken)
        {
            var data =  _repo.hotelSupplierSettingsRepository.FindById(request.Id);

            return new ResponseModel<HotelSupplierSettingDto>
            {
                Succeeded = true,
                Message = "Data fetched",
                Data = new HotelSupplierSettingDto
                {
                    Id= data.Id,
                    SupplierName = data.SupplierName,
                    ApiEndpoint = data.ApiEndpoint,
                    ApiKey = data.ApiKey,
                    PrecedenceOrder = data.PrecedenceOrder,
                    IsActive = data.IsActive
                }
            };

        }
    }
}
