using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Shared.CommonModel;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.Media.Queries.GetFileList
{
    public class GetFileListQueryHandler : IRequestHandler<GetFileListQuery, ResponseModel<List<FileDetailDto>>>
    {
        private readonly IRepositoryManager _repository;

        public GetFileListQueryHandler(IRepositoryManager repository)
        {
            _repository = repository;
        }

        public async Task<ResponseModel<List<FileDetailDto>>> Handle(GetFileListQuery request, CancellationToken cancellationToken)
        {
            var dataList = await _repository.mediaRepository.GetAll(request.TargetId, request.Origin);
            return new ResponseModel<List<FileDetailDto>>()
            {
                Data = dataList,
                Succeeded = true,
                Message = MessageConstants.Fetched
            };
        }
    }
}
