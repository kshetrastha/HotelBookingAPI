using AutoMapper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Shared.ResponseMessage;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hotelBooking.Application.Features.Master.Command.DeleteContactType
{
    public class DeleteContactTypeCommandHandler : IRequestHandler<DeleteContactTypeCommand, ResponseModel<string>>
    {
        private readonly IRepositoryManager _repository;
        private readonly IMapper _mapper;
        public DeleteContactTypeCommandHandler(IRepositoryManager repository , IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;   
        }

        public async Task<ResponseModel<string>> Handle (DeleteContactTypeCommand request , CancellationToken cancellationToken)
        {
            try
            {
                bool status = false;
                if (await _repository.contactTypeRepository.Delete(request) > 0)
                    status = true;
                return new ResponseModel<string>()
                {
                    Succeeded = status,
                    Message = status ? MessageConstants.Deleted : MessageConstants.Error
                };
            }
            catch (Exception ex)
            {
                throw;
            }
        }
    }
}
