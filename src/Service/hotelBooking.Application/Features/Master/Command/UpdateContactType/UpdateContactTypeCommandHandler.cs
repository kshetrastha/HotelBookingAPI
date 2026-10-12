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

namespace hotelBooking.Application.Features.Master.Command.UpdateContactType
{
    public class UpdateContactTypeCommandHandler : IRequestHandler<UpdateContactTypeCommand, ResponseModel<string>>
    {
        private readonly IRepositoryManager _repository;
        private readonly IMapper _mapper;
        public UpdateContactTypeCommandHandler(IRepositoryManager repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<ResponseModel<string>> Handle(UpdateContactTypeCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var data = _mapper.Map<ContactType>(request);
                _repository.contactTypeRepository.Update(data);
                await _repository.SaveAsync();
                return new ResponseModel<string>()
                {
                    Message = MessageConstants.UpdatedSuccess("Contact Type"),
                    Succeeded = true,
                };
            }
            catch (Exception ex)
            {
                throw;
            }
        }

    }
}
