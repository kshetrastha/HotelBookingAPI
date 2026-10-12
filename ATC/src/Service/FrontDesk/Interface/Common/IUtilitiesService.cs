using FrontDesk.Models.Common;

namespace FrontDesk.Interface.Common;

public interface IUtilitiesService : ITransientService
{
    List<DocumentDetailModel> DocumentList();
    bool CheckBackRequiredDocument(int Id);
}
