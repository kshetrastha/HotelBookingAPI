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

namespace hotelBooking.Application.Features.Master.Command.UpdateSurChargeType
{
    public class UpdateSurChargeTypeCommandHandler : IRequestHandler<UpdateSurChargeTypeCommand, ResponseModel<string>>
    {
        private readonly IRepositoryManager _repository;
        private readonly IMapper _mapper;
        public UpdateSurChargeTypeCommandHandler(IRepositoryManager repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }
        public async Task<ResponseModel<string>> Handle(UpdateSurChargeTypeCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var data = _mapper.Map<SurChargeType>(request);
                _repository.surChargeTypeRepository.Update(data);
                await _repository.SaveAsync();
                return new ResponseModel<string>
                {
                    Message = MessageConstants.UpdatedSuccess("SurCharge Type"),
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
