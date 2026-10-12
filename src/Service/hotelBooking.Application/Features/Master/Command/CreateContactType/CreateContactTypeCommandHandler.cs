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

namespace hotelBooking.Application.Features.Master.Command.CreateContactType
{
    public class CreateContactTypeCommandHandler :IRequestHandler<CreateContactTypeCommand,ResponseModel<string>>
    {
        private readonly IRepositoryManager _repository;
        private readonly IMapper _mapper;

        public CreateContactTypeCommandHandler(IRepositoryManager repository,IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;   
        }

        public async Task<ResponseModel<string>> Handle(CreateContactTypeCommand request,CancellationToken cancellationToken)
        {
            try
            {
                var data = _mapper.Map<ContactType>(request);
                 _repository.contactTypeRepository.Create(data);
                await _repository.SaveAsync();
                return new ResponseModel<string>
                {
                    Message = MessageConstants.CreatedSuccess("Contact Type"),
                    Succeeded = true
                };
            }
            catch (Exception ex)
            {
                throw;
            }
        }
    }
}
