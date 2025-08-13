using FCamara.CommissionCalculator.Infrastructure.Extensions;
using System.Reflection;

namespace FCamara.CommissionCalculator;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Add services to the container
        builder.Services.AddControllers();
        builder.Services.AddApplicationServices();
        builder.Services.AddApiValidation();
        
        // Configure API documentation
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen(c =>
        {
            c.SwaggerDoc("v1", new() 
            { 
                Title = "FCamara Commission Calculator API", 
                Version = "v1",
                Description = "API for calculating sales commissions and comparing with competitors"
            });
            
            var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
            var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
            if (File.Exists(xmlPath))
            {
                c.IncludeXmlComments(xmlPath);
            }
        });
        
        // Add CORS for frontend integration
        builder.Services.AddCors(options =>
        {
            options.AddDefaultPolicy(policy =>
            {
                policy.AllowAnyOrigin()
                      .AllowAnyMethod()
                      .AllowAnyHeader();
            });
        });

        var app = builder.Build();

        // Configure the HTTP request pipeline
        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI(c =>
            {
                c.SwaggerEndpoint("/swagger/v1/swagger.json", "FCamara Commission Calculator API v1");
                c.RoutePrefix = "swagger";
            });
        }
        else
        {
            app.UseHttpsRedirection();
        }
        
        app.UseCors();
        app.UseAuthorization();
        app.MapControllers();

        app.Run();
    }
}
