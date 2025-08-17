using CategoryAssignment.Commands.Dto;
using CategoryAssignment.db;
using CategoryAssignment.Repositories;
using CategoryAssignment.Repositories.Interfaces;
using CategoryAssignment.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;

namespace CategoryAssignment.config;

public class RegisterServices
{
    public void OnLoad(IServiceCollection services, IConfiguration configuration)
    {
        RegisterLocalDb(services, configuration);
        AllServicesEffect(services);
        RegisterSwagger(services);
        ServiceLoad(services);
    }

    public static void RegisterLocalDb(IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration["connectionStrings:localdb"];
        services.AddDbContext<ApplicationDatabase>(options=>
            options.UseSqlServer(connectionString, provider=>provider.EnableRetryOnFailure()));
    }

    public static void AllServicesEffect(IServiceCollection services)
    {
        services.AddEndpointsApiExplorer();
        services.AddAuthorization();
        services.AddControllers();
    }

    public static void RegisterSwagger(IServiceCollection services)
    {
        services.AddSwaggerGen(c =>
        {
            c.AddSecurityDefinition("ApiKey", new OpenApiSecurityScheme
            {
                Description = "The API key is needed",
                Type = SecuritySchemeType.ApiKey,
                Name = "x-api-key",
                In = ParameterLocation.Header,
                Scheme = "ApiKeyScheme"
            });

            var scheme = new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "ApiKey"
                }
            };

            var requirement = new OpenApiSecurityRequirement
            {
                { scheme, new List<string>() }
            };
            
            c.AddSecurityRequirement(requirement);
        });
    }

    public static void ServiceLoad(IServiceCollection services)
    {
        services.AddScoped(typeof(ICategoryRepository), typeof(CategoryRepository));
        services.AddScoped<ICategoryService, CategoryService>();
        services.AddScoped<CreateCategoryCommand>();
        services.AddMediatR(typeof(Program).Assembly);
    }
}