using hotelBooking.Application.Common.AppSession;
using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Infrastructure.PaymentIntegrations;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Features.Payment.Command.CreateTransactionLog;
using hotelBooking.Domain.Entities.Booking.DatabaseModel;
using hotelBooking.Domain.Entities.RoomRates.DatabaseModel;
using hotelBooking.Shared.Enumerations;
using hotelBooking.Shared.Enumerations.BookingEnumerations;
using hotelBooking.Shared.PaymentModel.SenangPayModels;
using hotelBooking.Shared.TravelPrologueModel;
using MediatR;
using System.Text.Json;

namespace hotelBooking.Application.Features.Client.Queries.PaymentUrl
{
    public class PaymentUrlForTravelPrologueQuery : IRequest<ResponseModel<CreateSenangPayModel>>
    {
        public string BookingOrderId { get; set; } = string.Empty;
    }

    public class PaymentUrlForTravelPrologueQueryHandler : IRequestHandler<PaymentUrlForTravelPrologueQuery, ResponseModel<CreateSenangPayModel>>
    {
        private readonly IRepositoryManager _repository;
        private readonly ISenangPayService _senangPayService;
        private readonly IMediator _mediator;


        public PaymentUrlForTravelPrologueQueryHandler(IRepositoryManager repository, ISenangPayService senangPayService, IMediator mediator)
        {
            _repository = repository;
            _senangPayService = senangPayService;
            _mediator = mediator;
        }

        public async Task<ResponseModel<CreateSenangPayModel>> Handle(PaymentUrlForTravelPrologueQuery request, CancellationToken cancellationToken)
        {
            Guid.TryParse(request.BookingOrderId, out var bookingOrderId);
            var data =  _repository.bookingOrderRepository.FindById(bookingOrderId);
            var requestData = JsonSerializer.Deserialize<BookHotelRequestModel>(data.SelectedRoomJson);
            var contactPerson = JsonSerializer.Deserialize<ContactPersonDetailDto>(data.ContactPersonJson);
            if(requestData!=null)
            {
                var totalInSGD = data.Amount + data.Surcharge;
                var SGDUSDRate = _repository.currencyRateRepository.FindByCondition(a => a.IsActive && !a.IsDeleted && a.Currency == "SGD",false).FirstOrDefault();
                var totalInUSD = totalInSGD * (SGDUSDRate?.Rate??1);

                var MYRUSDRate = _repository.currencyRateRepository.FindByCondition(a => a.IsActive && !a.IsDeleted && a.Currency == "MYR", false).FirstOrDefault();

                var totalInMYR = totalInUSD / (MYRUSDRate?.Rate??1);
                var total = (int)Math.Round((totalInMYR), MidpointRounding.AwayFromZero);



                var paymentModel = new CreateSenangPayModel()
                {
                    detail = $"Payment_for_TravelPrologue_hotel.",
                    amount = total.ToString(),
                    email = contactPerson?.Email??"",
                    name = contactPerson?.FullName ?? "",
                    phone = contactPerson?.PhoneNumber ?? "",
                    order_id = $"TP-{request.BookingOrderId}" ,
                    split_settlement = ""
                };
                paymentModel.hash = await _senangPayService.GetHash(paymentModel);
                var senangPayModel = new ResponseModel<CreateSenangPayModel>()
                {
                    Data = paymentModel,
                    Succeeded = true,
                };
                senangPayModel.Message = await _senangPayService.GetPaymentURL(paymentModel);
                data.PaymentStatus = (int)PaymentStatusEnum.Processing;
                data.PaymentRequest = JsonSerializer.Serialize(paymentModel);

                //await HandleUserTransaction();
                //await HandleHotelTransaction(hotelId);


                await _mediator.Send(new CreateTransactionLogCommand()
                {
                    TransactionType = TransactionType.Payment,
                    TransactionForType = TransactionForEnum.HotelBooking,
                    Amount = data.Amount+data.Surcharge,
                    AspNetUserId = data.UserId,
                    BookingId = data.Id.ToString(),
                    PaymentGateway = PaymentGateway.SenangPay,
                    Request = JsonSerializer.Serialize(paymentModel),
                    Remarks = $"Booking by Travel Prologue for {requestData.Travellers.Where(a=>a.TravellerType == "Adult").Count()} ADT and {requestData.Travellers.Where(a => a.TravellerType == "Child").Count()} CHLD ",
                });


                return senangPayModel;

            }


            if (data is null)
            {
                return new ResponseModel<CreateSenangPayModel>
                {
                    Succeeded = false,
                    Message = "Booking order not found",
                    Errors = new[] { "Booking order not found" }
                };
            }
            throw new NotImplementedException();
        }
       

    }
}
