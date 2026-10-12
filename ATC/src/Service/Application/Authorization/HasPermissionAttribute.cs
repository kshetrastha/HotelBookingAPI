using Application.Constants;
using Application.ServiceExtension;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Application.Authorization
{
    public class HasPermissionAttribute : Attribute, IAuthorizationFilter
    {
        private readonly string _action;
        private readonly string _resource;

        public HasPermissionAttribute(string action, string resource)
        {
            _action = action;
            _resource = resource;
        }

        public void OnAuthorization(AuthorizationFilterContext context)
        {
            var user = context.HttpContext.User;
            var permission = DefaultPermission.NameFor(_action, _resource);
            if (!user.HasPermission(permission))
                context.Result = new ForbidResult();
        }
    }
}
