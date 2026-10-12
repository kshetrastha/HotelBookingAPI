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
    public class GetListQuery : IRequest<ResponseModel<List<HotelSupplierSettingDto>>>
    {
    }
    public class GetListQueryHandler : IRequestHandler<GetListQuery, ResponseModel<List<HotelSupplierSettingDto>>>
    {
        private readonly IRepositoryManager _repository;
        public GetListQueryHandler(IRepositoryManager repository)
        {
            _repository = repository;
        }
        public async Task<ResponseModel<List<HotelSupplierSettingDto>>> Handle(GetListQuery request, CancellationToken cancellationToken)
        {
            var entities = _repository.hotelSupplierSettingsRepository.FindAll(true);
            var data= entities.Select(e => new HotelSupplierSettingDto
            {
                Id = e.Id,
                SupplierName = e.SupplierName,
                ApiEndpoint = e.ApiEndpoint,
                ApiKey = e.ApiKey,
                PrecedenceOrder = e.PrecedenceOrder,
                IsActive = e.IsActive

            }).ToList();
            return new ResponseModel<List<HotelSupplierSettingDto>>
            {
                Data = data,
                Message = "fetched",
                Succeeded = true
            };
        }
    }
}
