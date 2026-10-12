using AutoMapper;
using hotelBooking.Application.Common.AppSession;
using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.Client.DatabaseModel;
using MediatR;

namespace hotelBooking.Application.Features.Client.Command.CreateSearchHistory;

public class CreateSearchHistoryCommandhandler : IRequestHandler<CreateSearchHistoryCommand, ResponseModel<string>>
{
    private readonly IRepositoryManager _repository;
    private readonly IMapper _mapper;
    private readonly ICurrentUser _current;

    public CreateSearchHistoryCommandhandler(IRepositoryManager repository, IMapper mapper, ICurrentUser current)
    {
        _repository = repository;
        _mapper = mapper;
        _current = current;
    }

    public async Task<ResponseModel<string>> Handle(CreateSearchHistoryCommand request, CancellationToken cancellationToken)
    {
        var data = _mapper.Map<SearchHistory>(request);
        data.UserId = _current.GetUserId();
        _repository.searchHistoryService.Create(data);
        await _repository.SaveAsync();
        return new ResponseModel<string>(true, "Search history created successfully.", "");
    }
}

