using Application.Models.Common;
using Application.Models.SuperAdmin.GlobalSetting.HotelSupplierSetting;
using OfficeOpenXml;
using System.Reflection;

namespace Application.Helpers
{
    public static class ExcelHelper
    {


        public static ResponseModel<List<InternalHotelDto>> ReadExcelForInteralHotelList(IFormFile HotelFile)
        {
            ExcelPackage.License.SetNonCommercialOrganization("HotelBooking");
            var data = new List<InternalHotelDto>();
            using var stream = new MemoryStream();
            HotelFile.CopyToAsync(stream);

            using var package = new ExcelPackage(stream);
            var worksheet = package.Workbook.Worksheets[0];

            // --- Read header row and build a name -> column index dictionary ---
            var headerRow = worksheet.Cells[1, 1, 1, worksheet.Dimension.End.Column];
            var headers = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            foreach (var cell in headerRow)
            {
                var key = cell.Text.Trim();
                if (!string.IsNullOrWhiteSpace(key) && !headers.ContainsKey(key))
                {
                    headers[key] = cell.Start.Column;
                }
            }

            // --- Look up column indices by name ---
            if (!headers.TryGetValue("Hotel Name", out int hotelNameCol) ||
                !headers.TryGetValue("TP Hotel ID", out int tpHotelIdCol) ||
                !headers.TryGetValue("Hotelbed ID", out int hotelBedIdCol))
            {
                return new ResponseModel<List<InternalHotelDto>>
                {
                    Succeeded = false,
                    Message = "Required columns 'Hotel Name', 'TP Hotel ID', or 'Hotelbed ID' are missing.",
                    Data = null
                };
            }

            // --- Extract rows using resolved column indices ---
            int totalRows = worksheet.Dimension.End.Row;

            for (int row = 2; row <= totalRows; row++)
            {
                var hotelName = worksheet.Cells[row, hotelNameCol].Text?.Trim();
                var tpHotelId = worksheet.Cells[row, tpHotelIdCol].Text?.Trim();
                var hotelBedId = worksheet.Cells[row, hotelBedIdCol].Text?.Trim();

                if (string.IsNullOrWhiteSpace(hotelName) &&
                    string.IsNullOrWhiteSpace(tpHotelId) &&
                    string.IsNullOrWhiteSpace(hotelBedId))
                    continue;

                if (!string.IsNullOrEmpty(tpHotelId))
                {
                    data.Add(new InternalHotelDto
                    {
                        HotelName = hotelName,
                        TpHotelId = tpHotelId ?? "",
                        HotelBedId = hotelBedId
                    });
                }
                   
            }

            return new ResponseModel<List<InternalHotelDto>>
            {
                Succeeded = true,
                Message = "Exported",
                Data = data
            };

        }
    }
}
