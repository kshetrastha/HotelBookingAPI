namespace Application.Models.SuperAdmin.Package;

public class PackageItineraryMasterModel
{
    public PackageItineraryDto Itinerary { get; set; }
    public List<DayToDayItineraryCreateUpdateModel> ItineraryList { get; set; }
}
