using AutoMapper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Features.Hotel.Command.CreateHotelContactPerson;
using hotelBooking.Domain.Entities.Hotel.DatbaseModel;
using hotelBooking.Shared.ResponseMessage;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hotelBooking.Application.Features.Hotel.Command.CreateCountryGroup
{
    public class CreateCountryGroupCommandHandler : IRequestHandler<CreateCountryGroupCommand, ResponseModel<string>>
    {
        private readonly IRepositoryManager _repository;
        private readonly IMapper _mapper;

        public CreateCountryGroupCommandHandler(IRepositoryManager repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<ResponseModel<string>> Handle(CreateCountryGroupCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var model = _mapper.Map<GroupName>(request);
                await _repository.countryGroupRepository.AddCountryWiseGroup(model);
                return new ResponseModel<string> { Succeeded = true, Message = MessageConstants.CreatedSuccess("Country Group") };
            }
            catch (Exception)
            {
                throw;
            }
        }

    }
}
