using AutoMapper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.GuideAndTips.DatabaseModel;
using hotelBooking.Shared.ResponseMessage;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hotelBooking.Application.Features.GuideAndTips.Command.EditTour
{
    public class EditTourCommandHandler : IRequestHandler<EditTourCommand, ResponseModel<string>>
    {
        private readonly IMapper _mapper;
        private readonly IRepositoryManager _repository;

        public EditTourCommandHandler(IRepositoryManager repository, IMapper mapper)
        {
            _mapper = mapper;
            _repository = repository;
        }

        public async Task<ResponseModel<string>> Handle(EditTourCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var model = _repository.tourGuideRepository.FindById(request.Id);
                model.Title = request.Title;
                model.Description= request.Description;
                _repository.tourGuideRepository.Update(model);
                await _repository.SaveAsync();
                return new ResponseModel<string>
                {
                    Message = MessageConstants.UpdatedSuccess("Tour Guide"),
                    Data = request.Id.ToString(),
                    Succeeded = true
                };
            }
            catch (Exception ex)
            {

                throw;
            }
        }
    }
}
