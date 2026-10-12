using AutoMapper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.HotelRoom.DatabaseModel;
using hotelBooking.Domain.Entities.HotelRoom.DataTransferObjects;
using hotelBooking.Shared.ResponseMessage;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace hotelBooking.Application.Features.HotelRoom.Command.CreateHotelRoomNumber;
public class CreateHotelRoomNumberCommand : IRequest<ResponseModel<string>>
{
    public Guid HotelRoomTypeId { get; set; }
    public List<HotelRoomNumberDto> DataList { get; set; } = new();
}

public class CreateHotelRoomNumberCommandHandler : IRequestHandler<CreateHotelRoomNumberCommand, ResponseModel<string>>
{
    private readonly IRepositoryManager _repository;
    private readonly IMapper _mapper;

    public CreateHotelRoomNumberCommandHandler(IRepositoryManager repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<ResponseModel<string>> Handle(CreateHotelRoomNumberCommand request, CancellationToken cancellationToken)
    {
        var existingRoomNumbers = await _repository.hotelRoomNumberRepository
            .FindByCondition(x => x.HotelRoomTypeId == request.HotelRoomTypeId, true).ToListAsync(cancellationToken);
        var incomingIds = request.DataList.Select(x => x.Id).Where(id => id != Guid.Empty).ToHashSet();

        foreach (var room in existingRoomNumbers)
        {
            if (!incomingIds.Contains(room.Id))
            {
                room.IsDeleted = true;
            }
        }

        foreach (var dto in request.DataList)
        {
            var existing = existingRoomNumbers.FirstOrDefault(r => r.Id == dto.Id);

            if (existing != null)
            {
                _mapper.Map(dto, existing); // Update existing
                existing.IsDeleted = false;
            }
            else
            {
                var newEntity = _mapper.Map<HotelRoomNumber>(dto);
                newEntity.HotelRoomTypeId = request.HotelRoomTypeId;
                newEntity.IsDeleted = false;
                await _repository.hotelRoomNumberRepository.AddAsync(newEntity);
            }
        }

        await _repository.SaveAsync();

        return new ResponseModel<string>
        {
            Succeeded = true,
            Message = MessageConstants.UpdatedSuccess("Hotel Room Numbers")
        };

    }
}
