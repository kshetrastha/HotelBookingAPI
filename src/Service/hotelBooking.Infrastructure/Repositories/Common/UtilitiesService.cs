using hotelBooking.Application.Contracts.Infrastructure.Common;

namespace hotelBooking.Infrastructure.Repositories.Common
{
    public class UtilitiesService : IUtilitiesService
    {
        public string GenerateBookingNumber(string prefix)
        {
            string currentYear = DateTime.Now.Year.ToString();
            int length = 4;

            Random random = new Random();
            string randomNumber = GenerateRandomNumber(length, random);

            string result = $"{currentYear}{prefix}{randomNumber}";
            return result;
        }

        string GenerateRandomNumber(int length, Random random)
        {
            string result = "";
            for (int i = 0; i < length; i++)
            {
                result += random.Next(0, 10);
            }
            return result;
        }
    }
}
