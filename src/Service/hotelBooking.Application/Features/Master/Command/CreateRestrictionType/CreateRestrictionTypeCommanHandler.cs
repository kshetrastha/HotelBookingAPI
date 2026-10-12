using AutoMapper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.Master.DatabaseModel;
using hotelBooking.Shared.ResponseMessage;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hotelBooking.Application.Features.Master.Command.CreateRestrictionType
{
    public class CreateRestrictionTypeCommanHandler : IRequestHandler<CreateRestrictionTypeComman, ResponseModel<string>>
    {
        private readonly IRepositoryManager _repository;
        private readonly IMapper _mapper;

        public CreateRestrictionTypeCommanHandler(IRepositoryManager repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;   

        }
        public async Task<ResponseModel<string>> Handle(CreateRestrictionTypeComman request, CancellationToken cancellationToken)
        {
            try
            {
                var data = _mapper.Map<RestrictionType>(request);
                _repository.restrictionTypeRepository.Create(data);
                await _repository.SaveAsync();
                return new ResponseModel<string>()
                {
                    Message = MessageConstants.CreatedSuccess("Restriction type"),
                    Succeeded = true
                };
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
