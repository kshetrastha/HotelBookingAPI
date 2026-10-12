namespace Application.Helpers
{
    public static class GuidHelper
    {
        public static string CommaSeperatedIds(this List<Guid> IdList)
        {
            var urlString = "Id=";
            for (var i = 0; i < IdList.Count; i++)
            {
                urlString += IdList[i].ToString();
                if(i <  IdList.Count - 1)
                    urlString += "&Id=";
            }
            return urlString; 
        }
    }
}
