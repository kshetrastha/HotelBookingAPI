using AutoMapper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.HotelRoom.DatabaseModel;
using hotelBooking.Shared.ResponseMessage;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hotelBooking.Application.Features.HotelRoom.Command.CreateHotelRoomAttribute
{
    public class CreateHotelRoomAttributeCommandHandler : IRequestHandler<CreateHotelRoomAttributeCommand,ResponseModel<string>>
    {
        private readonly IRepositoryManager _repository;
        private readonly IMapper _mapper;
        public CreateHotelRoomAttributeCommandHandler(IRepositoryManager repository,IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;   
        }
        public async Task<ResponseModel<string>> Handle(CreateHotelRoomAttributeCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var data = _mapper.Map<IEnumerable<BeddingRoomTypeAttribute>>(request.RoomAttributeList);
                await _repository.hotelRoomAttributeRepository.AddUpdateBasedOnCondition(data);
                await _repository.SaveAsync();
                return new ResponseModel<string>
                {
                    Succeeded = true,
                    Message = MessageConstants.CreatedSuccess("Hotel Room Attribute")
                };
            } 
            catch (Exception ex) {
                throw;
            }
        }
    }
}
