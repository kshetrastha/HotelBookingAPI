using Microsoft.AspNetCore.Mvc;

namespace Application.Controllers.Common
{
    public class BaseController : Controller
    {

        int _pageNum = Int32.MinValue, _pageSize = Int32.MinValue;

        #region Pagination setting
        public int PageNum
        {

            get
            {
                try
                {
                    if ((!Int32.TryParse(Request.Query["PageNum"].FirstOrDefault(), out _pageNum) &&
                         !Int32.TryParse(Request.Form["PageNum"].FirstOrDefault(), out _pageNum)) ||
                         _pageNum <= 0)
                    {
                        _pageNum = 1;
                    }
                }
                catch (Exception ex)
                {

                    if ((!Int32.TryParse(Request.Query["PageNum"].FirstOrDefault(), out _pageNum)) ||
                                       _pageNum <= 0)
                    {
                        _pageNum = 1;
                    }
                }


                return _pageNum;
            }
        }

        public int PageSize
        {
            get
            {
                try
                {
                    if ((!Int32.TryParse(Request.Query["PageSize"].FirstOrDefault(), out _pageSize) &&
                !Int32.TryParse(Request.Form["PageSize"].FirstOrDefault(), out _pageSize)) ||
                _pageSize <= 0)
                    {
                        _pageSize = 12;//DefaultPageSizes.Default;
                    }
                }
                catch (Exception)
                {

                    if ((!Int32.TryParse(Request.Query["PageSize"].FirstOrDefault(), out _pageSize)) ||
                _pageSize <= 0)
                    {
                        _pageSize = 12;//DefaultPageSizes.Default;
                    }
                }

                return _pageSize;
            }
        }

        public string OrderBy
        {
            get
            {
                try
                {
                    if (!string.IsNullOrWhiteSpace(Request.Query["OrderBy"].FirstOrDefault()))
                        return Request.Query["OrderBy"].FirstOrDefault();

                    if (!string.IsNullOrWhiteSpace(Request.Form["OrderBy"].FirstOrDefault()))
                        return Request.Form["OrderBy"].FirstOrDefault();
                }
                catch (Exception)
                {
                    if (!string.IsNullOrWhiteSpace(Request.Query["OrderBy"].FirstOrDefault()))
                        return Request.Query["OrderBy"].FirstOrDefault();
                }

                return null;
            }
        }

        public bool OrderByAscending
        {
            get
            {
                bool temp = false;
                try
                {
                    if (!bool.TryParse(Request.Query["OrderByAscending"].FirstOrDefault(), out temp))
                        if (!bool.TryParse(Request.Form["OrderByAscending"].FirstOrDefault(), out temp))
                            return false;
                }
                catch (Exception)
                {

                    if (!bool.TryParse(Request.Query["OrderByAscending"].FirstOrDefault(), out temp))
                        return false;
                }

                return temp;
            }
        }
        #endregion

    }

}
