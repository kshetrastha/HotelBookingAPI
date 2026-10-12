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

namespace hotelBooking.Application.Features.Hotel.Command.DeleteCountryGroup
{
    public class DeleteCountryGroupCommandHandler : IRequestHandler<DeleteCountryGroupCommand, ResponseModel<string>>
    {
        private readonly IRepositoryManager _repository;
        private readonly IMapper _mapper;

        public DeleteCountryGroupCommandHandler(IRepositoryManager repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<ResponseModel<string>> Handle(DeleteCountryGroupCommand request, CancellationToken cancellationToken)
        {
            try
            {
                bool status = false;
                if (await _repository.countryGroupRepository.Delete(request) > 0)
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
