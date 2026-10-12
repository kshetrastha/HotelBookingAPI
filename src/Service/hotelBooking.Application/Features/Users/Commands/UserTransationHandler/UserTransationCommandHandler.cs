using AutoMapper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.UserDetails.DatabaseModel;
using hotelBooking.Shared.Enumerations.Extension;
using hotelBooking.Shared.Enumerations.GlobalSettingEnumeration;
using MediatR;

namespace hotelBooking.Application.Features.Users.Commands.UserTransationHandler;

public class UserTransationCommandHandler : IRequestHandler<UserTransationCommand, ResponseModel<string>>
{
    private readonly IMapper _mapper;
    private readonly IRepositoryManager _repository;

    public UserTransationCommandHandler(IMapper mapper, IRepositoryManager repository)
    {
        _mapper = mapper;
        _repository = repository;
    }

    public async Task<ResponseModel<string>> Handle(UserTransationCommand request, CancellationToken cancellationToken)
    {
        decimal loyaltyAllocationPercentage = await LoyaltyAllocationPercentage();
        decimal loyaltyPointAmount = await LoyaltyPointAmount();

        var data = _mapper.Map<UserTransaction>(request);
        if (!request.IsWalkIn)
        {
            data.GlobalLoyaltyPoint = loyaltyPointAmount;
            data.LoyaltyAllocation = loyaltyAllocationPercentage;
            var point = (data.PaidAmount * loyaltyAllocationPercentage) / loyaltyPointAmount;
            data.PointGained = point;
        }
        _repository.userTransactionRepository.Create(data);
        await _repository.SaveAsync();
        return new ResponseModel<string>()
        {
            Data = "Transaction Added Successfully!",
            Succeeded = true
        };
    }

    public async Task<decimal> LoyaltyAllocationPercentage()
    {
        var loyaltyAllocation = _repository.globalSettingRepository.Get(GlobalSettingEnum.LoyaltyAllocation);
        if (loyaltyAllocation != null)
            return decimal.Parse(loyaltyAllocation.Value);
        else
            return decimal.Parse(GlobalSettingEnum.LoyaltyPoint.GetDisplayDescription());
    }

    public async Task<decimal> LoyaltyPointAmount()
    {
        var loyaltyPoint = _repository.globalSettingRepository.Get(GlobalSettingEnum.LoyaltyPoint);

        if (loyaltyPoint != null)
            return decimal.Parse(loyaltyPoint.Value);
        else
            return decimal.Parse(GlobalSettingEnum.LoyaltyPoint.GetDisplayDescription());
    }
}