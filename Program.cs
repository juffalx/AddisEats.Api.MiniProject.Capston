
using AddisEats.Api.MiniProject.Capston.Filters;
using AddisEats.Api.MiniProject.Capston.Middleware;
using AddisEats.Api.MiniProject.Capston.Services.OrderService;
using AddisEats.Api.MiniProject.Capston.Services.RestaurantService;
using AddisEats.Api.MiniProject.Capston.Services.Test;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Reflection;
using System.IO;
using AddisEats.Api.MiniProject.Capston.Services.AuthService;
using Microsoft.AspNetCore.Identity;
using AddisEats.Api.MiniProject.Capston.Models;
using AddisEats.Api.MiniProject.Capston.Configuration;


var builder = WebApplication.CreateBuilder(args);
builder.Services.AddScoped<IRestaurantService, RestaurantService>();
builder.Services.AddScoped<IOrderService, OrderService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<TestScopedService>();
builder.Services.AddScoped<AuditActionFilter>();
builder.Services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();
builder.Services.AddHttpContextAccessor();
builder.Services.Configure<JwtOptions>(
    builder.Configuration.GetSection("Jwt")
);
builder.Services.AddControllers()
    .AddJsonOptions(o =>
    {
        o.JsonSerializerOptions.PropertyNamingPolicy =
            JsonNamingPolicy.CamelCase;

        o.JsonSerializerOptions.DefaultIgnoreCondition =
            JsonIgnoreCondition.WhenWritingNull;

        o.JsonSerializerOptions.Converters.Add(
            new JsonStringEnumConverter()
        );
    })
    .AddMvcOptions(options =>
    {
        options.Filters.AddService<AuditActionFilter>();
    });


builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new()
    {
        Title = "Addis Eats API",
        Version = "v1",
        Description = "API for managing restaurants, menus, and customer orders."
    });

    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);

    options.IncludeXmlComments(xmlPath);
});

var app = builder.Build();

app.Map("/admin", adminApp =>
{
    adminApp.UseMiddleware<ApiKeyMiddleware>();

});

// app.MapGet("/test-error", () =>
// {
//     throw new Exception("Test exception");
// });

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseMiddleware<ExceptionMiddleware>();

app.UseMiddleware<CorrelationIdMiddleware>();

app.UseMiddleware<RequestTimingMiddleware>();

app.UseCors("frontend");

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();




app.Run();
