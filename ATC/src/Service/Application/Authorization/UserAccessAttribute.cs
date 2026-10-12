using Application.Enum;
using Application.ServiceExtension;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Application.Authorization
{
    public class UserAccessAttribute : Attribute, IAuthorizationFilter
    {
        public void OnAuthorization(AuthorizationFilterContext context)
        {
            var user = context.HttpContext.User;
            if (user.IsSuperAdmin() || !user.IsShowAdminSidebar())
                return;
            if (!user.Identity.IsAuthenticated)
            {
                context.Result = new UnauthorizedResult();
                return;
            }
            if ((!(user.UserType() == (int)UserType.Admin)) && !user.IsShowAdminSidebar())
            {
                context.Result = new ForbidResult();
            }
        }
    }
}
