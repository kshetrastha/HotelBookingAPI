using HotelBooking_Client.Enum;
using HotelBooking_Client.Models.Hotel;
using HotelBooking_Client.ServiceExtension.DataTypeExtension;
using System.Reflection;

namespace HotelBooking_Client.ServiceExtension
{
    public static class SurchargeHelper
    {

        public static float CalculateTotalSurcharge(List<ExternalHotelSurcharge> surcharges,
            DateOnly CheckInDate, DateOnly CheckOutDate,
            int Adult, int Child, int Room, double HotelRate)
        {
            float surcharge = 0;
            foreach (var charges in surcharges.GroupBy(a => a.SurchargeId))
            {
                var charge = charges.Where(a => CheckInDate < a.EndDate
                && CheckOutDate > a.StartDate).OrderByDescending(x => x.Amount).First();
                if (charge == null)
                    continue;
                bool isApplicable = CheckInDate < charge.EndDate
                && CheckOutDate > charge.StartDate;

                if (!isApplicable) continue; // Fix #2

                int totalNights = CheckOutDate.DayNumber - CheckInDate.DayNumber;
                float? amount = 0;
                int multiplier = charge.SurChargeType.AccommodationType == (int)AccommodationType.Pax
                ? (Child + Adult)
                : 1;

                if (charge.IsAmountPercentage)
                {
                    if (charge.Amount == null)
                        charge.Amount = 0;

                    amount = (float)(((charge.Amount) / 100 * ((HotelRate))) * multiplier); // Fix #1
                }
                else
                {
                    amount = (float)(charge.Amount ?? 0) * multiplier;
                }

                // Fix #3 - Per Night multiplies by nights, Per Stay is already a flat total
                if (charge.SurChargeType.AccommodationPeriodType == (int)AccommodationPeriodType.Night && !charge.IsAmountPercentage)
                {
                    amount *= totalNights;
                }

                surcharge += amount ?? 0;
               
            }
            return surcharge;
        }

    }
    public static class TPRoomHelper
    {
        public static int GetRoomCategory(string roomCat)
        {
            int RoomCategory = 0;
            if (roomCat.ToUpper() == TravelPrologueRoomCategory.Superior.GetDescription())
            {
                RoomCategory = (int)TravelPrologueRoomCategory.Superior;
            }
            else if (roomCat.ToUpper() == TravelPrologueRoomCategory.Deluxe.GetDescription())

            {
                RoomCategory = (int)TravelPrologueRoomCategory.Deluxe;
            }
            else if (roomCat.ToUpper() == TravelPrologueRoomCategory.Premium.GetDescription())
            {
                RoomCategory = (int)TravelPrologueRoomCategory.Premium;

            }
            return RoomCategory;
        }

    }
}
