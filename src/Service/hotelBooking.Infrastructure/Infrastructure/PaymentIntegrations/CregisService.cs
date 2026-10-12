using hotelBooking.Application.Common.AppSession;
using hotelBooking.Application.Common.Helper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Infrastructure.PaymentIntegrations;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Contracts.Persistence.MarketData;
using hotelBooking.Application.Features.Client.Queries.BookingDetail;
using hotelBooking.Application.Features.Cregis.Command;
using hotelBooking.Application.Features.Hotel.Command.HotelTransationHandler;
using hotelBooking.Application.Features.Payment.Command.CreateTransactionLog;
using hotelBooking.Application.Features.Users.Commands.UserTransationHandler;
using hotelBooking.Domain.Entities.Booking.DatabaseModel;
using hotelBooking.Domain.Entities.Cregis.DatabaseEntity;
using hotelBooking.Shared.CregisModels;
using hotelBooking.Shared.DexScreenerModel;
using hotelBooking.Shared.Enumerations;
using hotelBooking.Shared.Enumerations.BookingEnumerations;
using hotelBooking.Shared.TravelPrologueModel;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace hotelBooking.Infrastructure.Infrastructure.PaymentIntegrations
{
    public class CregisService : ICregisService
    {
        private readonly IDexScreenerGateway _dexGetway;
        private readonly ICregisPaymentRepository _payRepo;
        private readonly IClientGVCTokenAddressRepository _clientGVCTokenAddressRepository;
        private readonly ICregisCheckoutGateway _gateway;
        private readonly ICregisPaymentLogRepository _logRepo;
        private readonly IRepositoryManager _repository;
        private readonly IMediator _mediator;
        private readonly ICurrentUser _currentUser;
        public CregisService(IDexScreenerGateway dexGetway, ICregisPaymentRepository payRepo, IClientGVCTokenAddressRepository clientGVCTokenAddressRepository, ICregisCheckoutGateway gateway, ICregisPaymentLogRepository logRepo, IRepositoryManager repository, IMediator mediator, ICurrentUser currentUser)
        {
            _dexGetway = dexGetway;
            _payRepo = payRepo;
            _clientGVCTokenAddressRepository = clientGVCTokenAddressRepository;
            _gateway = gateway;
            _logRepo = logRepo;
            _repository = repository;
            _mediator = mediator;
            _currentUser = currentUser;
        }

        public async Task<ResponseModel<CregisAddressResponse>> GetAddress(GenerateAddressCommand command, CancellationToken ct)
        {

            var totalInSGD = command.Amount;
            var SGDUSDRate = _repository.currencyRateRepository.FindByCondition(a => a.IsActive && !a.IsDeleted && a.Currency == command.Currency, false).FirstOrDefault();
            var totalInUSD = totalInSGD * (SGDUSDRate?.Rate ?? 1);
            var totalAmount = (int)Math.Round((totalInUSD), MidpointRounding.AwayFromZero);


            string clientId = command.ClientId;
            var chainType = command.ChainType?.Trim() ?? string.Empty;
            var isGvc = chainType.Equals("GVC-BEP20", StringComparison.OrdinalIgnoreCase);
            var isUsdt = chainType.Equals("USDT-BEP20", StringComparison.OrdinalIgnoreCase);
            if (!isGvc && !isUsdt)
                return new ResponseModel<CregisAddressResponse> { Message = "Invalid chain type.", Succeeded = false };
            SevenDigitGenerator.Initialize();
            string orderId = SevenDigitGenerator.Generate7Digits();
            var tokenRateInfo = new DexPairDto();
            if (isGvc)
                tokenRateInfo = await _dexGetway.GetTokenPairAsync(ct);

            var payReq = new CregisPaymentRequest
            {
                BookingRef = command.BookingRef,
                ClientId = clientId,
                OrderId = orderId,
                RequestAmount = totalAmount,
                OrderCurrency = isGvc ? "GVC" : "USDT",
                Status = CregisStatus.Pending,
                BookingSource = command.BookingSource,
                RequestDateUtc = DateTime.Now,
                TokenRate = isGvc &&
                            tokenRateInfo != null && decimal.TryParse(tokenRateInfo.PriceUsd, out var rate) && rate > 0 ? rate : null
            };
            payReq = await _payRepo.CreatePendingAsync(payReq, ct);
            if (isGvc)
            {
                var existingAddress = await _clientGVCTokenAddressRepository.GetByClientIdAsync(clientId);

                string paymentAddress;
                if (existingAddress != null && !string.IsNullOrWhiteSpace(existingAddress.GvcTokenAddress))
                {
                    paymentAddress = existingAddress.GvcTokenAddress;
                }
                else
                {
                    var address = await _gateway.CreateAddressAsync("2510", $"{clientId}_TPUSERS", ct);                                  
                  
                    if (address == null || address.Code != "00000" || address.Data == null || string.IsNullOrWhiteSpace(address.Data.Address))
                    {
                        payReq.Status = CregisStatus.Failed;
                        payReq.Remarks = address != null
                            ? $"Error Code: {address.Code}, Message: {address.Msg}"
                            : "Unknown error from payment gateway.";
                        await _payRepo.SaveAsync(ct);

                        return new ResponseModel<CregisAddressResponse>
                        {
                            Message = "Failed to initiate payment.",
                            Succeeded = false,
                            Data = address
                        };
                    }

                    var newAddress = new ClientGVCTokenAddress
                    {
                        ClientId = clientId,
                        GvcTokenAddress = address.Data.Address,
                        ChainId = 2510,
                        IsActive = true,
                        CreatedDate = DateTime.Now
                    };

                    await _clientGVCTokenAddressRepository.CreateAsync(newAddress);
                    paymentAddress = address.Data.Address;
                }

                payReq.PaymentAddress = paymentAddress;
                await _payRepo.SaveAsync(ct);
                if (command.BookingSource == CregisBookingSource.TpHotel)
                {
                    Guid.TryParse(command.BookingRef, out var bookingOrderId);
                    var data = _repository.bookingOrderRepository.FindById(bookingOrderId);
                    var requestData = JsonSerializer.Deserialize<BookHotelRequestModel>(data.SelectedRoomJson);

                    await _mediator.Send(new CreateTransactionLogCommand()
                    {
                        TransactionType = TransactionType.Payment,
                        TransactionForType = TransactionForEnum.HotelBooking,
                        Amount = data.Amount + data.Surcharge,
                        AspNetUserId = data.UserId,
                        BookingId = data.Id.ToString(),
                        PaymentGateway = PaymentGateway.Cregis,
                        Request = JsonSerializer.Serialize(payReq),
                        Remarks = $"Booking by Travel Prologue for {requestData.Travellers.Where(a => a.TravellerType == "Adult").Count()} ADT and {requestData.Travellers.Where(a => a.TravellerType == "Child").Count()} CHLD ",
                    });
                }
                else if (command.BookingSource == CregisBookingSource.Hotel)
                {
                    var model = (await _mediator.Send(new BookingDetailQuery() { BookingId = command.BookingRef })).Data;

                    var bookingDetail = await _repository.bookingDetailRepository.FindByCondition(x => x.BookingNumber == model.BookingNumber, true).FirstOrDefaultAsync();

                    await _mediator.Send(new CreateTransactionLogCommand()
                    {
                        TransactionType = bookingDetail.PaymentStatus == PaymentStatusEnum.Deposited ? TransactionType.Deposit : TransactionType.Payment,
                        TransactionForType = TransactionForEnum.HotelBooking,
                        Amount = bookingDetail.PaidAmount,
                        AspNetUserId = _currentUser.GetUserId().ToString(),
                        BookingId = bookingDetail.BookingNumber,
                        PaymentGateway = PaymentGateway.Cregis,
                        Request = bookingDetail.PaymentRequest,
                        Remarks = $"Booking for {bookingDetail.Adult} ADT and {bookingDetail.Child} CHLD",
                    });
                    await _mediator.Send(new UserTransationCommand()
                    {
                        AspNetUserId = _currentUser.GetUserId().ToString(),
                        BookingDetailId = bookingDetail.Id,
                        BookingNumber = bookingDetail.BookingNumber,
                        TotalAmount = bookingDetail.TotalAmount,
                        PaidAmount = bookingDetail.PaidAmount,
                        DiscountedAmount = bookingDetail.DiscountAmount,
                        PaymentStatus = PaymentStatusEnum.Pending,
                        TransactionFor = TransactionForEnum.HotelBooking,
                        PointUsed = bookingDetail.DiscountAmount
                    });
                    Guid hotelId = model.RoomList.Select(x => x.HotelId).First();
                    decimal comissionPercentage = 0;

                    await _mediator.Send(new HotelTransactionCommand()
                    {
                        BookingDetailId = bookingDetail.Id,
                        BookingNumber = bookingDetail.BookingNumber,
                        TotalAmount = bookingDetail.TotalAmount,
                        ComissionPercentage = comissionPercentage,
                        PaymentStatus = PaymentStatusEnum.Pending,
                        HotelDetailsId = hotelId,
                        HotelAmount = model.TotalAmount,
                        Commission = (1 - comissionPercentage) * bookingDetail.TotalAmount,
                        CommissionStatus = PaymentStatusEnum.Pending,
                        IsWalkIn = false
                    });
                }


                // If you truly need RequestedAmount = (ReceivedAmount / TokenRate),
                // protect against divide-by-zero and nulls.
                decimal requestedAmount = 0m;
                if (payReq.TokenRate > 0 && payReq.RequestAmount > 0)
                    requestedAmount = Math.Round((decimal)(payReq.RequestAmount / payReq.TokenRate), 8, MidpointRounding.AwayFromZero);

                var response = new CregisAddressResponse
                {
                    Code = "00000",
                    Msg = "ok",
                    Data = new CregisAddressData
                    {
                        Address = paymentAddress,
                        RequestedAmount = requestedAmount,
                        TokenRate = payReq.TokenRate
                    }
                };

                return new ResponseModel<CregisAddressResponse>
                {
                    Message = "Payment initiated.",
                    Succeeded = true,
                    Data = response
                };
            }
            if (isUsdt)
            {
                var checkOut = new CheckoutRequest
                {
                    OrderId = payReq.OrderId,
                    Timestamp = DateTimeOffset.Now.ToUnixTimeMilliseconds(),
                    OrderAmount = payReq.RequestAmount.ToString(),
                    OrderCurrency = "USD",
                    PayerId = command.ClientId.ToString()
                };

                var (reqJson, res) = await _gateway.CreatePaymentOrderAsync(checkOut, ct);

                await _logRepo.AddAsync(new CregisPaymentLog
                {
                    BookingRef = payReq.BookingRef,
                    RequestId = payReq.Id,
                    LogType = CregisLogType.CreateRequest,
                    Url = res?.Data?.CheckoutUrl,
                    RequestJson = reqJson
                }, ct);

                await _logRepo.SaveAsync(ct);

                string resJson = res != null ? JsonSerializer.Serialize(res) : "";

                await _logRepo.AddAsync(new CregisPaymentLog
                {
                    BookingRef = payReq.BookingRef,
                    RequestId = payReq.Id,
                    LogType = CregisLogType.CreateResponse,
                    HttpStatusCode = (!string.IsNullOrEmpty(res?.Code) && res.Code == "00000") ? 200 : 400,
                    ResponseJson = resJson
                }, ct);
                await _logRepo.SaveAsync(ct);

                if (res != null && res.Code == "00000" && res.Msg == "ok")
                {
                    var paymentInfo = res.Data?.PaymentInfo?.FirstOrDefault();
                    payReq.PaymentAddress = paymentInfo?.PaymentAddress;
                    payReq.CregisId = res.Data?.CregisId;
                    payReq.CheckoutUrl = res.Data?.CheckoutUrl;
                    payReq.ValueInUSDT = !string.IsNullOrWhiteSpace(paymentInfo?.ExchangeRate)
                        ? Convert.ToDecimal(paymentInfo.ExchangeRate)
                        : 0m;
                    payReq.ChainType = paymentInfo?.ReceiveCurrency;
                    payReq.OrderCurrency = res.Data?.OrderCurrency ?? "USD";

                    await _payRepo.SaveAsync(ct);

                    var response = new CregisAddressResponse
                    {
                        Code = "00000",
                        Msg = "ok",
                        Data = new CregisAddressData
                        {
                            Address = payReq.PaymentAddress ?? "",
                            RequestedAmount = payReq.RequestAmount
                        }
                    };
                    if (command.BookingSource == CregisBookingSource.TpHotel)
                    {
                        Guid.TryParse(command.BookingRef, out var bookingOrderId);
                        var data = _repository.bookingOrderRepository.FindById(bookingOrderId);
                        var requestData = JsonSerializer.Deserialize<BookHotelRequestModel>(data.SelectedRoomJson);

                        await _mediator.Send(new CreateTransactionLogCommand()
                        {
                            TransactionType = TransactionType.Payment,
                            TransactionForType = TransactionForEnum.HotelBooking,
                            Amount = totalAmount,
                            AspNetUserId = data.UserId,
                            BookingId = data.Id.ToString(),
                            PaymentGateway = PaymentGateway.Cregis,
                            Request = JsonSerializer.Serialize(payReq),
                            Remarks = $"Booking by Travel Prologue for {requestData.Travellers.Where(a => a.TravellerType == "Adult").Count()} ADT and {requestData.Travellers.Where(a => a.TravellerType == "Child").Count()} CHLD ",
                        });
                    }
                    else if (command.BookingSource == CregisBookingSource.Hotel)
                    {
                        var model = (await _mediator.Send(new BookingDetailQuery() { BookingId = command.BookingRef })).Data;

                        var bookingDetail = await _repository.bookingDetailRepository.FindByCondition(x => x.BookingNumber == model.BookingNumber, true).FirstOrDefaultAsync();

                        await _mediator.Send(new CreateTransactionLogCommand()
                        {
                            TransactionType = bookingDetail.PaymentStatus == PaymentStatusEnum.Deposited ? TransactionType.Deposit : TransactionType.Payment,
                            TransactionForType = TransactionForEnum.HotelBooking,
                            Amount = totalAmount,
                            AspNetUserId = _currentUser.GetUserId().ToString(),
                            BookingId = bookingDetail.BookingNumber,
                            PaymentGateway = PaymentGateway.Cregis,
                            Request = JsonSerializer.Serialize(payReq),
                            Remarks = $"Booking for {bookingDetail.Adult} ADT and {bookingDetail.Child} CHLD",
                        });
                        await _mediator.Send(new UserTransationCommand()
                        {
                            AspNetUserId = _currentUser.GetUserId().ToString(),
                            BookingDetailId = bookingDetail.Id,
                            BookingNumber = bookingDetail.BookingNumber,
                            TotalAmount = bookingDetail.TotalAmount,
                            PaidAmount = bookingDetail.PaidAmount,
                            DiscountedAmount = bookingDetail.DiscountAmount,
                            PaymentStatus = PaymentStatusEnum.Pending,
                            TransactionFor = TransactionForEnum.HotelBooking,
                            PointUsed = bookingDetail.DiscountAmount
                        });
                       
                        Guid hotelId = model.RoomList.Select(x => x.HotelId).First();
                        decimal comissionPercentage = 0;

                        await _mediator.Send(new HotelTransactionCommand()
                        {
                            BookingDetailId = bookingDetail.Id,
                            BookingNumber = bookingDetail.BookingNumber,
                            TotalAmount = bookingDetail.TotalAmount,
                            ComissionPercentage = comissionPercentage,
                            PaymentStatus = PaymentStatusEnum.Pending,
                            HotelDetailsId = hotelId,
                            HotelAmount = model.TotalAmount,
                            Commission = (1 - comissionPercentage) * bookingDetail.TotalAmount,
                            CommissionStatus = PaymentStatusEnum.Pending,
                            IsWalkIn = false
                        });
                    }
                    return new ResponseModel<CregisAddressResponse>
                    {
                        Message = "Payment initiated.",
                        Succeeded = true,
                        Data = response
                    };
                }

                payReq.Status = CregisStatus.Failed;
                payReq.Remarks = res != null
                    ? $"Error Code: {res.Code}, Message: {res.Msg}"
                    : "Unknown error from payment gateway.";
                await _payRepo.SaveAsync(ct);

                return new ResponseModel<CregisAddressResponse>
                {
                    Message = "Failed to initiate payment.",
                    Succeeded = false

                };
            }
            return new ResponseModel<CregisAddressResponse> { Message = "Unhandled chain type.", Succeeded = false };

        }
    }

}
