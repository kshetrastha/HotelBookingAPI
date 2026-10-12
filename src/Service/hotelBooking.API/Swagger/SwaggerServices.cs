using Microsoft.OpenApi.Models;
using hotelBooking.Application.Common.Helper;

namespace hotelBooking.API.Swagger
{
    public static class SwaggerServices
    {
        public static IServiceCollection AddSwaggerServices(this IServiceCollection services, IConfiguration config)
        {
            var swaggerSettings = config.GetSection(nameof(SwaggerSettings)).Get<SwaggerSettings>();
            services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo { Title = "hotelBooking", Version = "v1" });
                // classes with the same name exist in different namespaces (e.g. TpRoomLists,
                // ContactPersonDetailDto), so schema ids must include the namespace
                c.CustomSchemaIds(type => type.FullName!.Replace("+", "."));
                c.AddSecurityDefinition(swaggerSettings.AuthenticationScheme,
                new OpenApiSecurityScheme
                {
                    Description = "JWT Authorization header using the Bearer scheme.",
                    Name = swaggerSettings.HeaderName, // Authorization
                    In = ParameterLocation.Header,
                    Type = SecuritySchemeType.Http,
                    Scheme = swaggerSettings.BearerPrefix
                });

                c.AddSecurityRequirement(new OpenApiSecurityRequirement
               {
                {
                    new OpenApiSecurityScheme
                    {
                        Reference = new OpenApiReference
                        {
                            Type = ReferenceType.SecurityScheme,
                            Id = swaggerSettings.AuthenticationScheme
                        }
                    },
                    new List<string>()
                }
               });
            });
            return services;
        }

        public static IApplicationBuilder configureSwagger(this IApplicationBuilder builder, IConfiguration config)
        {
            builder.UseDeveloperExceptionPage();
            builder.UseSwagger();
            builder.UseSwaggerUI(c => { c.SwaggerEndpoint("/swagger/v1/swagger.json", "HotelBooking"); });
            return builder;
        }
    }
}
