using Microsoft.AspNetCore.Mvc;
using System.Text.Json.Serialization;

namespace HotelBooking_Client.Models.Common
{
    public class PaginationModel
    {
        [JsonIgnore]
        int _pageSize = 10, _pageNum = 1;
        [JsonIgnore]
        string _orderBy = String.Empty;
        [JsonIgnore]
        bool _orderByAscending = false;

        public int TotalPage { get; set; }

        public int TotalRows { get; set; }
        [BindProperty(SupportsGet = true)]
        public int PageNum
        {
            get { return _pageNum; }
            set { _pageNum = value; }
        }

        [BindProperty(SupportsGet = true)]
        public int PageSize
        {
            get { return _pageSize; }
            set { _pageSize = value; }
        }

        public string OrderBy
        {
            get { return _orderBy; }
            set
            {
                //if (StringHelper.ContainsSQLDangerousString(value))
                //    throw new ArgumentException("The specified order by property contains potentially dangerous characters.");
                _orderBy = value;
            }
        }

        public bool OrderByAscending
        {
            get { return _orderByAscending; }
            set { _orderByAscending = value; }
        }
    }
}
