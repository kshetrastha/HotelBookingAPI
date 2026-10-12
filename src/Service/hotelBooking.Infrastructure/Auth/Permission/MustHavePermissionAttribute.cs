using hotelBooking.Shared.Authorization;
using hotelBooking.Shared.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Filters;

namespace hotelBooking.Infrastructure.Auth.Permission
{
    public class MustHavePermissionAttribute : AuthorizeAttribute, IAuthorizationFilter
    {
        private readonly string _action;
        private readonly string _resource;

        public MustHavePermissionAttribute(string action, string resource)
        {
            _action = action;
            _resource = resource;
        }

        public void OnAuthorization(AuthorizationFilterContext context)
        {
            var user = context.HttpContext.User;
            var permission = DefaultPermission.NameFor(_action, _resource);
            if (!user.IsSuperAdmin())
                Policy = permission;
        }
    }
}
