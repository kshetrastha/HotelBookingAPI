using AutoMapper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.Hotel.DatbaseModel;
using hotelBooking.Shared.ResponseMessage;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hotelBooking.Application.Features.Hotel.Command.UpdateCountryGroup
{
    public class UpdateCountryGroupCommandHandler : IRequestHandler<UpdateCountryGroupCommand,ResponseModel<string>>
    {
        private readonly IRepositoryManager _repository;
        private readonly IMapper _mapper;

        public UpdateCountryGroupCommandHandler(IRepositoryManager repository,IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;   
        }

        public async Task<ResponseModel<string>> Handle(UpdateCountryGroupCommand request , CancellationToken cancellationToken)
        {
            try
            {
                var model = _mapper.Map<GroupName>(request);

                await _repository.countryGroupRepository.UpdateCountryWiseGroup(model);
                return new ResponseModel<string>()
                {
                    Succeeded = true,
                    Message = MessageConstants.UpdatedSuccess("Country group")
                };
            }
            catch (Exception ex)
            {
                throw;
            }
        }
    }
}
