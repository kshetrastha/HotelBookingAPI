using AutoMapper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.Package.DatabaseModel;
using hotelBooking.Domain.Entities.Package.DataTransferObjects;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.Package.Queries.StaticPriceDetail;
public class StaticPriceDetailQuery : IRequest<ResponseModel<List<CreateUpdateStaticPriceModel>>>
{
    public Guid Id { get; set; }
}

public class StaticPriceDetailQueryHandler : IRequestHandler<StaticPriceDetailQuery, ResponseModel<List<CreateUpdateStaticPriceModel>>>
{
    private readonly IRepositoryManager _repository;
    private readonly IMapper _mapper;

    public StaticPriceDetailQueryHandler(IRepositoryManager repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<ResponseModel<List<CreateUpdateStaticPriceModel>>> Handle(StaticPriceDetailQuery request, CancellationToken cancellationToken)
    {
        var data = _repository.staticPackagePriceRepository.FindByCondition(x => x.StaticDetailId == request.Id, false).ToList();
        if (data == null || !data.Any())
        {
            var masterFile = _repository.masterPriceFieldRepository.FindByCondition(x => x.IsActive && !x.IsDeleted, false).OrderBy(x => x.Order).ToList();
            var dataList = new List<StaticPackagePrice>();
            foreach (var item in masterFile)
            {
                dataList.Add(new StaticPackagePrice
                {
                    StaticDetailId = request.Id,
                    MasterPriceId = item.Id,
                    IsActive = true,
                    IsDeleted = false,
                });
            }
            await _repository.staticPackagePriceRepository.AddRangeAsync(dataList);
            await _repository.SaveAsync();
            data = _repository.staticPackagePriceRepository.FindByCondition(x => x.StaticDetailId == request.Id, false).ToList();
        }

        return new ResponseModel<List<CreateUpdateStaticPriceModel>>()
        {
            Data = _mapper.Map<List<CreateUpdateStaticPriceModel>>(data),
            Succeeded = true,
            Message = MessageConstants.Fetched
        };
    }
}
