using System.Text.RegularExpressions;

namespace HotelBooking_Client.ServiceExtension.DataTypeExtension
{
    public static class StringExtension
    {
        public static string ExtractTextFromHtml(this string? html)
        {
            if (string.IsNullOrWhiteSpace(html))
            {
                return "";
            }

            string plainText = Regex.Replace(html, "<[^>]+?>", " ");
            plainText = System.Net.WebUtility.HtmlDecode(plainText).Trim();

            return plainText;
        }
    }
}