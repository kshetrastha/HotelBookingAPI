using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.Package.DatabaseModel;
using hotelBooking.Shared.ResponseMessage;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace hotelBooking.Application.Features.Package.Command.CreateUpdatePackageHotel;

public class CreateUpdatePackageHotelCommand : IRequest<ResponseModel<string>>
{
    public Guid PackageId { get; set; }
    public List<Guid> HotelDetailIds { get; set; }
}

public class CreateUpdatePackageHotelCommandHandler : IRequestHandler<CreateUpdatePackageHotelCommand, ResponseModel<string>>
{
    private readonly IRepositoryManager _repository;

    public CreateUpdatePackageHotelCommandHandler(IRepositoryManager repository)
    {
        _repository = repository;
    }

    public async Task<ResponseModel<string>> Handle(CreateUpdatePackageHotelCommand request, CancellationToken cancellationToken)
    {
        var data = _repository.packageHotelRepository.FindByCondition(x => x.StaticDetailId == request.PackageId, true).ToList();
        var package = await _repository.staticPackage.FindByCondition(p => p.Id == request.PackageId, trackChanges: true)
            .Include(p => p.PackageHotel) // Navigation property
            .FirstOrDefaultAsync();

        if (package == null)
            return new ResponseModel<string> { Succeeded = false, Message = "Package not found" };

        // Get incoming hotel IDs
        var requestHotelIds = request.HotelDetailIds?.ToHashSet() ?? new HashSet<Guid>();
        package.PackageHotel ??= new List<PackageHotel>();

        // Add new hotels or undelete soft-deleted ones
        foreach (var hotelId in requestHotelIds)
        {
            var existingHotel = package.PackageHotel.FirstOrDefault(h => h.HotelDetailsId == hotelId);

            if (existingHotel == null)
            {
                package.PackageHotel.Add(new PackageHotel
                {
                    StaticDetailId = package.Id,
                    HotelDetailsId = hotelId,
                    IsDeleted = false
                });
            }
            else if (existingHotel.IsDeleted)
            {
                existingHotel.IsDeleted = false;
            }
        }

        // Soft-delete removed hotels
        foreach (var hotel in package.PackageHotel.Where(h => !requestHotelIds.Contains(h.HotelDetailsId)))
        {
            hotel.IsDeleted = true;
        }

        // Save the changes
        _repository.staticPackage.Update(package);
        await _repository.SaveAsync();
        return new ResponseModel<string>()
        {
            Succeeded = true,
            Message = MessageConstants.UpdatedSuccess("Package Hotel")
        };
    }
}
