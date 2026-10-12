namespace hotelBooking.Domain.Common.Client;
public class ChildAdultListModel
{
    public int RoomNumber { get; set; }
    public int Adult { get; set; }
    public int Child { get; set; }
    public List<ChildAgeModel> ChildAges { get; set; } = new();

}
public class ChildAgeModel
{
    public int ChildIndex { get; set; }
    public int ChildAge { get; set; }
    public int RoomNumber { get; set; }
}
public class PAXUserDetailModel
{
    public int RoomNumber { get; set; }
    public string? FullName { get; set; }
    public string? Country { get; set; }
}