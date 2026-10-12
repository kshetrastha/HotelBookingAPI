using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.Settings.DatabaseModel;
using MediatR;

namespace hotelBooking.Application.Features.HotelSupplierSetting.Command
{
    public class AddUpdateCommand : IRequest<ResponseModel<string>>
    {
        public Guid? Id { get; set; }
        public string SupplierName { get; set; }
        public string ApiEndpoint { get; set; }
        public string ApiKey { get; set; }
        public int PrecedenceOrder { get; set; }
    }
    public class AddUpdateCommandHandler : IRequestHandler<AddUpdateCommand, ResponseModel<string>>
    {
        private readonly IRepositoryManager _repositoryManager;

        public AddUpdateCommandHandler(IRepositoryManager repositoryManager)
        {
            _repositoryManager = repositoryManager;
        }

        public async Task<ResponseModel<string>> Handle(AddUpdateCommand request, CancellationToken cancellationToken)
        {
            if (request.Id != null && request.Id!= Guid.Empty)
            {
                var data = _repositoryManager.hotelSupplierSettingsRepository.FindById(request.Id.Value);
                if (data != null)
                {
                    data.SupplierName = request.SupplierName;
                    data.ApiEndpoint = request.ApiEndpoint;
                    data.ApiKey = request.ApiKey;
                    data.PrecedenceOrder = request.PrecedenceOrder;
                    _repositoryManager.hotelSupplierSettingsRepository.Update(data);
                    await _repositoryManager.SaveAsync();
                }
                else
                {
                    return new ResponseModel<string>
                    {
                        Data = null,
                        Succeeded = true,
                        Errors = null,
                        Message = "Hotel Supplier Setting saved successfully."
                    };
                }
            }
            else
            {
                var data = new HotelSupplierSettings
                {
                    SupplierName = request.SupplierName,
                    ApiEndpoint = request.ApiEndpoint,
                    ApiKey = request.ApiKey,
                    PrecedenceOrder = request.PrecedenceOrder
                };
                await _repositoryManager.hotelSupplierSettingsRepository.AddAsync(data);

            }
            return new ResponseModel<string>
            {
                Data = null,
                Succeeded = true,
                Errors = null,
                Message = "Hotel Supplier Setting saved successfully."
            };

        }
    }
}
