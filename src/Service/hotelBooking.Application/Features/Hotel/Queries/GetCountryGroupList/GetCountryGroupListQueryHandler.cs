using AutoMapper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Features.Hotel.Queries.GetContactPersonList.Dto;
using hotelBooking.Application.Features.Hotel.Queries.GetCountryGroupList.Dto;
using hotelBooking.Shared.ResponseMessage;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hotelBooking.Application.Features.Hotel.Queries.GetCountryGroupList
{
    public class GetCountryGroupListQueryHandler :IRequestHandler<GetCountryGroupListQuery,ResponseModel<CountryGroupPaginationDto>>
    {
        private readonly IRepositoryManager _repository;
        private readonly IMapper _mapper;

        public GetCountryGroupListQueryHandler(IRepositoryManager repository ,IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }
        public async Task<ResponseModel<CountryGroupPaginationDto>> Handle(GetCountryGroupListQuery request, CancellationToken cancellationToken)
        {
            var data = await _repository.countryGroupRepository.GetListAsync(request);
            return new ResponseModel<CountryGroupPaginationDto>
            {
                Data = data,
                Succeeded = true,
                Message = MessageConstants.Fetched
            };
        }
    }
}
