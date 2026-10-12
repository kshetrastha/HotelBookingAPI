using HotelBooking_Client.Models;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using HotelBooking_Client.Exceptions;

namespace HotelBooking_Client.Middleware
{
    public class ExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        public ExceptionHandlingMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (CustomServerException ex)
            {
                if (context.Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                {
                    throw ex;
                }
                await HandleApiExceptionAsync(context, new ErrorViewModel
                {
                    Message = ex.Message,
                    StatusCode = ex.StatusCode
                });
            }
            catch (TokenExpiredException ex)
            {
                await HandleTokenExpired(context);
            }
            catch (Exception exception)
            {
                if (context.Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                {
                    throw exception;
                }

                HttpStatusCode status = HttpStatusCode.InternalServerError;

                switch (exception)
                {
                    default:
                        status = HttpStatusCode.InternalServerError;
                        break;
                }

                await HandleApiExceptionAsync(context, new ErrorViewModel
                {
                    Message = exception.Message,
                    StatusCode = status
                });
            }
        }

        private async Task HandleTokenExpired(HttpContext context)
        {
            context.Response.ContentType = "text/html";
            context.Response.Redirect("/Account/Login");
            return;
        }

        private async Task HandleApiExceptionAsync(HttpContext context, ErrorViewModel exception)
        {
            context.Response.ContentType = "text/html";
            context.Response.StatusCode = (int)exception.StatusCode;

            var viewResult = new ViewResult
            {
                ViewName = "Error",
                StatusCode = (int)exception.StatusCode,
                ViewData = new ViewDataDictionary(new EmptyModelMetadataProvider(), new ModelStateDictionary())
                {
                    Model = exception,
                }
            };
            var actionContext = new ActionContext(context, new RouteData(), new ActionDescriptor());
            await viewResult.ExecuteResultAsync(actionContext);
        }
    }
}
