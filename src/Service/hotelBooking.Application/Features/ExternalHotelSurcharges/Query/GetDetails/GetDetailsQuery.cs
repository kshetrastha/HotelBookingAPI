using AutoMapper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Features.ExternalHotelSurcharges.Query.GetPaginated.DTO;
using hotelBooking.Domain.Entities.ExternalHotelSurcharges.DatabaseModel;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hotelBooking.Application.Features.ExternalHotelSurcharges.Query.GetDetails
{
    public class GetDetailsQuery : IRequest<ResponseModel<ExternalSurchargeDto>>
    {
        public Guid Id { get; set; }
    }
    public class GetDetailsQueryHandler : IRequestHandler<GetDetailsQuery, ResponseModel<ExternalSurchargeDto>>
    {
        private readonly IRepositoryManager _repository;
        private readonly IMapper _mapper;

        public GetDetailsQueryHandler(IRepositoryManager repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }
        public async Task<ResponseModel<ExternalSurchargeDto>> Handle(GetDetailsQuery request, CancellationToken cancellationToken)
        {
            var data =  _repository.externalHotelSurchaseRepository.FindById(request.Id);

            var model = _mapper.Map<ExternalSurchargeDto>(data);
            return new ResponseModel<ExternalSurchargeDto>(model);
        }
    }
}
