using AutoMapper;
using MediatR;
using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities;

namespace hotelBooking.Application.Features.Users.Commands.CreateUserDetails
{
    public class CreateUserDetailsCommandHandler : IRequestHandler<CreateUserDetailsCommand, ResponseModel<string>>
    {
        private readonly IRepositoryManager _repository;
        private readonly IMapper _mapper;
        public CreateUserDetailsCommandHandler(IRepositoryManager repository, IMapper mapper)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
            _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
        }
        public async Task<ResponseModel<string>> Handle(CreateUserDetailsCommand request, CancellationToken cancellationToken)
        {
            var userDetailEntity = _mapper.Map<UserDetail>(request);
            userDetailEntity.IsDeleted = false;
            userDetailEntity.CreatedBy = request.AspNetUserId!=null ?Guid.Parse(request.AspNetUserId) : Guid.Empty;
            _repository.userDetailsRepository.Create(userDetailEntity);
            await _repository.SaveAsync();
            return new ResponseModel<string> { Succeeded = true, Message="User detail added successfully" };
        }
    }
}
