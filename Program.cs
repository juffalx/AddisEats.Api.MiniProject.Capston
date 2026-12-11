
using AddisEats.Api.MiniProject.Capston.Filters;
using AddisEats.Api.MiniProject.Capston.Middleware;
using AddisEats.Api.MiniProject.Capston.Services.OrderService;
using AddisEats.Api.MiniProject.Capston.Services.RestaurantService;
using AddisEats.Api.MiniProject.Capston.Services.Test;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Reflection;
using Microsoft.OpenApi;
using AddisEats.Api.MiniProject.Capston.Services.AuthService;
using Microsoft.AspNetCore.Identity;
using AddisEats.Api.MiniProject.Capston.Models;
using AddisEats.Api.MiniProject.Capston.Configuration;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using AddisEats.Api.MiniProject.Capston.Services.MenuService;
using AddisEats.Api.MiniProject.Capston.Authorization;
using System.Threading.RateLimiting;
using System.Globalization;
using System.Security.Claims;
using Microsoft.AspNetCore.RateLimiting;
using AddisEats.Api.MiniProject.Capston.Services.FileStorage;
using AddisEats.Api.MiniProject.Capston.Notifications;
using AddisEats.Api.MiniProject.Capston.Hubs;
using AddisEats.Api.MiniProject.Capston.Services.ComplaintService;
using AddisEats.Api.MiniProject.Capston.Ai;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddScoped<IRestaurantService, RestaurantService>();
builder.Services.AddScoped<IOrderService, OrderService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<TestScopedService>();
builder.Services.AddScoped<AuditActionFilter>();
builder.Services.AddScoped<IMenuService, MenuService>();
builder.Services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();
builder.Services.AddHttpContextAccessor();
builder.Services.Configure<JwtOptions>(builder.Configuration.GetSection("Jwt"));
builder.Services.AddScoped<IAuthorizationHandler, OrderOwnerHandler>();
builder.Services.AddScoped<IAuthorizationHandler, OrderRestaurantHandler>();
builder.Services.AddScoped<IAuthorizationHandler, MenuItemOwnerHandler>();
builder.Services.AddScoped<IFileStorage, LocalFileStorage>();
builder.Services.AddScoped<FileEmailSender>();
builder.Services.AddScoped<IEventHandler<OrderStatusChanged>, OrderStatusChangedHubHandler>();
builder.Services.AddScoped<IComplaintService, ComplaintService>();
builder.Services.AddScoped<IEventHandler<ComplaintRaised>, ComplaintRaisedHandler>();
builder.Services.Configure<AiOptions>(builder.Configuration.GetSection("Ai"));
builder.Services.AddScoped<FakeAiClient>();
builder.Services.AddScoped<IAiClient, SwitchableAiClient>();   // the flag lives here

builder.Services.AddHttpClient<HostedAiClient>((sp, c) =>
{
    var o = sp.GetRequiredService<Microsoft.Extensions.Options.IOptions<AiOptions>>().Value;
    c.BaseAddress = new Uri(string.IsNullOrWhiteSpace(o.BaseUrl) ? "http://localhost/" : o.BaseUrl);
    c.Timeout = TimeSpan.FromSeconds(o.TimeoutSeconds);
    if (!string.IsNullOrWhiteSpace(o.ApiKey))
        c.DefaultRequestHeaders.Authorization =
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", o.ApiKey);
});
builder.Services.AddMemoryCache();
builder.Services.AddScoped<CachingAiClient>();
builder.Services.AddScoped<IAiClient>(sp => sp.GetRequiredService<CachingAiClient>()); builder.Services.AddScoped<IEmailSender>(sp =>
{
    IEmailSender inner = sp.GetRequiredService<FileEmailSender>();

    if (sp.GetRequiredService<IConfiguration>().GetValue<bool>("Notifications:SimulateTimeouts"))
    {
        inner = new FlakyEmailSender(inner, 2);
    }

    return new RetryingEmailSender(inner, sp.GetRequiredService<ILogger<RetryingEmailSender>>());
}); builder.Services.AddSingleton<ITemplateRenderer, TemplateRenderer>();
builder.Services.AddSingleton<ITemplateRenderer, TemplateRenderer>();
builder.Services.AddSingleton<IEventBus, InProcessEventBus>();
builder.Services.AddScoped<IEventHandler<OrderPlaced>, OrderPlacedEmailHandler>();
// AddAuthentication() selects the authentication system.
// AddJwtBearer() configures how that system handles Bearer tokens.

//JWT configuration 4 ነገሮችን ያጣራልናል
// 1Check	Question
// Signing key	ተቀይሯል ወይስ አልተቀየረም?
// Issuer	ቶክኑን የሰጠው ማነው?
// Audience	Was this token intended for our application?
// Lifetime	Has this token expired?
builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {


        var jwt = builder.Configuration.GetSection("Jwt").Get<JwtOptions>()!;

        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,  // signiture ቼክ ይደረጋል መቀየር አለመቀየሩ
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwt.SecretKey) // ቼክ ለማድረጊያ secretKey ከ appseting ባይንድ ከተድረገው ላይ ተጠቀም
            ),

            ValidateIssuer = true,  // check Issuer from jwt.Issuer ምንክንያቱም jwt ማለት ክሬት ለማድረግ የተጠቀምናቸው ዳታዎች ላይ ነው
            ValidIssuer = jwt.Issuer,

            ValidateAudience = true, // check audience from jwt.audience
            ValidAudience = jwt.Audience,

            ValidateLifetime = true,  // ላይቭታይሙንም ቼክ አድርገው expired ሆኗል ወይስ አልሆነም ሚለውን
            ClockSkew = TimeSpan.FromSeconds(30)  //ቼክ ሲያደርግ የተወሰነ ልዩነት ፍቀድ በዚ ጊዜ 30 ሰከንድ የዘገየ ይቀበላል 
        };


        options.Events = new JwtBearerEvents
        {
            OnMessageReceived = context =>
            {
                var token = context.Request.Query["access_token"];

                if (!string.IsNullOrEmpty(token) &&
                context.HttpContext.Request.Path.StartsWithSegments("/hubs"))
                {
                    context.Token = token;
                }

                return Task.CompletedTask;
            }
        };
    }
    );




builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("VerifiedRestaurant", policy =>
{
    policy.RequireRole("Restaurant");
    policy.RequireClaim("verified", "true"); // adjust claim type/value if your token uses a different claim name, e.g., "is_verified"
});
    options.FallbackPolicy = new AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .Build();

    options.AddPolicy("OrderOwnerPolicy", policy =>
        policy.Requirements.Add(new OrderOwnerRequirement()));

    options.AddPolicy("MenuItemOwnerPolicy", policy =>
policy.Requirements.Add(new MenuItemOwnerRequirement()));
});






builder.Services.AddSignalR();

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

    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Addis Eats API",
        Version = "v1",
        Description = "API for managing restaurants, menus, and customer orders."
    });

    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Paste your JWT token here (no need to type 'Bearer ')."
    });

    options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
    {
        [new OpenApiSecuritySchemeReference("Bearer", document)] = []
    });

    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);

    options.IncludeXmlComments(xmlPath);
});

builder.Services.AddCors(options =>
{
    options.AddPolicy("frontend", policy =>
    {
        policy.WithOrigins("http://localhost:3000")
      .AllowAnyHeader()
      .AllowAnyMethod()
      .AllowCredentials();
    });
});

builder.WebHost.ConfigureKestrel(options =>
{
    options.Limits.MaxRequestBodySize = 2 * 1024 * 1024;
});

builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

    options.AddFixedWindowLimiter("auth", limiter =>
    {
        limiter.PermitLimit = 5;
        limiter.Window = TimeSpan.FromMinutes(1);
        limiter.QueueLimit = 0;
    });

    options.AddPolicy("orders", context =>
    {
        var userId =
            context.User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? context.User.FindFirstValue("sub")
            ?? context.Connection.RemoteIpAddress?.ToString()
            ?? "unknown";

        return RateLimitPartition.GetFixedWindowLimiter(
            userId,
            _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 10,
                Window = TimeSpan.FromMinutes(1),
                QueueLimit = 0
            });
    });

    options.OnRejected = (context, cancellationToken) =>
    {
        if (context.Lease.TryGetMetadata(
            MetadataName.RetryAfter, out var retryAfter))
        {
            context.HttpContext.Response.Headers.RetryAfter =
                Math.Ceiling(retryAfter.TotalSeconds)
                    .ToString(CultureInfo.InvariantCulture);
        }

        return ValueTask.CompletedTask;
    };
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

if (app.Environment.IsDevelopment())
{
    app.MapPost("/dev/ai/parse", (ParseProbe p) =>
        Results.Ok(AiResponseParser.Parse(p.Raw))).AllowAnonymous();
}
app.UseMiddleware<ExceptionMiddleware>();

app.UseMiddleware<CorrelationIdMiddleware>();

app.UseMiddleware<RequestTimingMiddleware>();
app.UseRouting();

app.UseCors("frontend");

app.UseSecurityHeaders();

app.UseHttpsRedirection();

app.UseAuthentication();

app.UseRateLimiter();

app.UseAuthorization();

app.MapControllers();

app.MapHub<OrderHub>("/hubs/orders");


app.Run();
