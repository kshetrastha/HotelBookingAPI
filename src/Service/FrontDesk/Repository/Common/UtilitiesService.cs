using FrontDesk.Interface.Common;
using FrontDesk.Models.Common;

namespace FrontDesk.Repository.Common;

public class UtilitiesService : IUtilitiesService
{
    public List<DocumentDetailModel> DocList = new List<DocumentDetailModel>()
    {
        new DocumentDetailModel() { Id = 0,Name = "Select type", IsBackRequired = true},
        new DocumentDetailModel() { Id = 1,Name = "Passport", IsBackRequired = true},
        new DocumentDetailModel() { Id =2, Name = "Driver's license", IsBackRequired = false},
        new DocumentDetailModel() { Id =3, Name= "National ID card", IsBackRequired = false}
    };

    public List<DocumentDetailModel> DocumentList()
    {
        return DocList;
    }

    public bool CheckBackRequiredDocument(int Id)
    {
        return DocList.Where(x => x.Id == Id).FirstOrDefault().IsBackRequired;
    }

}
