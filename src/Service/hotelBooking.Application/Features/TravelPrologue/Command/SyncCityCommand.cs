using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Infrastructure.TravelPrologue;
using hotelBooking.Application.Contracts.Persistence.Base;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace hotelBooking.Application.Features.TravelPrologue.Command
{
    public class SyncCityCommand : IRequest<ResponseModel<string>>
    {
        public string CountryCode { get; set; }

    }
    public class SyncCityCommandHandler : IRequestHandler<SyncCityCommand, ResponseModel<string>>
    {
        private readonly ITravelPrologueService _travelPrologue;
        private readonly IRepositoryManager _repo;
        public SyncCityCommandHandler(ITravelPrologueService travelPrologue, IRepositoryManager repo)
        {
            _travelPrologue = travelPrologue;
            _repo = repo;
        }
        public async Task<ResponseModel<string>> Handle(SyncCityCommand request, CancellationToken cancellationToken)
        {
            var data = await _travelPrologue.GetCityList(request.CountryCode);
            var cities = await _repo.regionRepository.GetAllCitybyCountryCode(request.CountryCode);
            foreach (var item in data.Cities)
            {
                var city = cities.Where(x => x.CityName == item.CityName).FirstOrDefault();
                if (city == null)
                {
                    await _repo.regionRepository.AddCity(new Domain.Entities.Region.DatabaseModel.City
                    {
                        CityName = item.CityName,
                        TravelAffiliatesId = item.CityId,
                        StateId = cities.FirstOrDefault()?.StateId ?? 0

                    });
                }
                else
                {
                    city.TravelAffiliatesId = item.CityId;
                    await _repo.regionRepository.UpdateCity(city);
                }
            }
            await _repo.SaveAsync();
            return new ResponseModel<string>
            {
                Data = "City Sync Completed",
                Succeeded = true,
                Message = "City Sync Completed"
            };
        }
    }
}
