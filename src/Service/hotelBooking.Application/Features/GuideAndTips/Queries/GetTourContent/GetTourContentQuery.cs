using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.GuideAndTips.Queries.GetTourContent;
public class GetTourContentQuery : IRequest<ResponseModel<string>>
{
    public Guid Id { get; set; }
}

public class GetTourContentQueryHandler : IRequestHandler<GetTourContentQuery, ResponseModel<string>>
{
    private readonly IRepositoryManager _repository;

    public GetTourContentQueryHandler(IRepositoryManager repository)
    {
        _repository = repository;
    }
    public async Task<ResponseModel<string>> Handle(GetTourContentQuery request, CancellationToken cancellationToken)
    {
        var data = _repository.tourGuideRepository.FindById(request.Id);
        return new ResponseModel<string>()
        {
            Data = data.Content,
            Succeeded = true,
            Message = MessageConstants.Fetched
        };
    }
}