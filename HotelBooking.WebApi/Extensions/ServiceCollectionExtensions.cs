using System.Text.Json.Serialization;
using HotelBooking.Application.Interfaces.Infrastructure;
using HotelBooking.WebApi.Filters;
using HotelBooking.WebApi.Models;
using HotelBooking.WebApi.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.OpenApi;

namespace HotelBooking.WebApi.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddWebApi(this IServiceCollection services)
    {
        services.AddHttpContextAccessor();
        services.AddScoped<ICurrentUserService, CurrentUserService>();

        services.AddControllers(options => options.Filters.Add<ValidationFilter>())
            .AddJsonOptions(options =>
            {
                options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
            })
            .ConfigureApiBehaviorOptions(options =>
            {
                options.InvalidModelStateResponseFactory = context =>
                {
                    var errors = context.ModelState
                        .Where(e => e.Value?.Errors.Count > 0)
                        .ToDictionary(
                            e => e.Key,
                            e => e.Value!.Errors
                                .Select(x => string.IsNullOrWhiteSpace(x.ErrorMessage) ? "Invalid value" : x.ErrorMessage)
                                .ToArray());

                    return new BadRequestObjectResult(new ErrorResponse
                    {
                        StatusCode = 400,
                        Message = "Validation failed",
                        Errors = errors,
                        TraceId = context.HttpContext.TraceIdentifier
                    });
                };
            });

        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen(c =>
        {
            c.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "Hotel Booking API",
                Version = "v1",
                Description = "REST API for hotel room booking"
            });

            c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
            {
                Name = "Authorization",
                Type = SecuritySchemeType.Http,
                Scheme = "Bearer",
                BearerFormat = "JWT",
                In = ParameterLocation.Header,
                Description = "Enter JWT token (without the 'Bearer' prefix)"
            });

            c.AddSecurityRequirement(document => new OpenApiSecurityRequirement
            {
                [new OpenApiSecuritySchemeReference("Bearer", document)] = []
            });
        });

        return services;
    }
}
