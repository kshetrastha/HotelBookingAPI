using AutoMapper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.Hotel.DataTransferObjects;
using hotelBooking.Shared.ResponseMessage;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace hotelBooking.Application.Features.Hotel.Queries.GetCountryGroupDetail
{
    public class GetCountryGroupDetailQueryHandler : IRequestHandler<GetCountryGroupDetailQuery,ResponseModel<UpdateCountryGroupDto>>
    {
        private readonly IRepositoryManager _repository;
        private readonly IMapper _mapper;    

        public GetCountryGroupDetailQueryHandler(IRepositoryManager repository, IMapper mapper)
        {
            _repository = repository;   
            _mapper = mapper;
        }

        public async Task<ResponseModel<UpdateCountryGroupDto>> Handle(GetCountryGroupDetailQuery request, CancellationToken cancellationToken)
        {
            var data = await _repository.countryGroupRepository.GetDetail(request);
            return new ResponseModel<UpdateCountryGroupDto>()
            {
                Data = data,
                Succeeded = true,
                Message = MessageConstants.Fetched
            };
        }
    }
}
