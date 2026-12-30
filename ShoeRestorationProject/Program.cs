using System.Security.Claims;
using System.Text;
using Mapster;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Scalar.AspNetCore;
using Serilog;
using Serilog.Events;
using ShoeRestorationProject.Features.Countries.Service;
using ShoeRestorationProject.Features.Jwt;
using ShoeRestorationProject.Infrastructure.Repositories.Implementations;
using ShoeRestorationProject.Repositories;
using ShoeRestorationProject.Repositories.Implementations;
using ShoeRestorationProject.Infrastructure.Repositories;
using ShoeRestorationProject.Infrastructure.Persistence;
using ShoeRestorationProject.Features.Brands.Service;
using ShoeRestorationProject.Features.Colors.Service;
using ShoeRestorationProject.Features.Conditions.Service;
using ShoeRestorationProject.Features.MeasurementMetrics.Service;
using ShoeRestorationProject.Features.Jwt.Service;
using ShoeRestorationProject.Features.MeasurementProperties.Service;
using ShoeRestorationProject.Features.ShoeMeasurements.Service;
using ShoeRestorationProject.Features.ShoeImages.Service;
using ShoeRestorationProject.Features.Shoes.Service;
using ShoeRestorationProject.Features.ShoeTypes.Service;
using ShoeRestorationProject.Features.SizeMetrics.Service;
using ShoeRestorationProject.Features.Sizes.Service;
using ShoeRestorationProject.Features.SkinTypes.Service;
using ShoeRestorationProject.Features.Roles.Service;
using ShoeRestorationProject.Features.Users.Service;
using Microsoft.AspNetCore.Authentication;
using ShoeRestorationProject.Middleware;

Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
    .Enrich.FromLogContext()
    .WriteTo.File(
        path: "Logs/log.txt",
        rollingInterval: RollingInterval.Day,
        retainedFileCountLimit: 30,
        outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} [{Level:u3}] {Message:lj}{NewLine}{Exception}")
    .WriteTo.Console(
        outputTemplate: "{Timestamp:HH:mm:ss} [{Level:u3}] {Message:lj}{NewLine}{Exception}")
    .CreateLogger();

var builder = WebApplication.CreateBuilder(args);
builder.Host.UseSerilog();

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        connectionString,
        sql => sql.MigrationsAssembly(typeof(AppDbContext).Assembly.FullName)));

builder.Services.AddTransient<GlobalExceptionHandlerMiddleware>();

#region Adding Repositories

builder.Services.AddScoped(typeof(IRepository<,>), typeof(Repository<,>));


builder.Services.AddMapster();

#endregion

#region Adding Services

builder.Services.AddScoped<IBrandService, BrandService>();
builder.Services.AddScoped<IColorService, ColorService>();
builder.Services.AddScoped<IConditionService, ConditionService>();
builder.Services.AddScoped<ICountryService, CountryService>();
builder.Services.AddScoped<IMeasurementMetricService, MeasurementMetricService>();
builder.Services.AddScoped<IMeasurementPropertyService, MeasurementPropertyService>();
builder.Services.AddScoped<IShoeMeasurementService, ShoeMeasurementService>();
builder.Services.AddScoped<IShoeImageService, ShoeImageService>();
builder.Services.AddScoped<IShoeService, ShoeService>();
builder.Services.AddScoped<IShoeTypeService, ShoeTypeService>();
builder.Services.AddScoped<ISizeMetricService, SizeMetricService>();
builder.Services.AddScoped<ISizeService, SizeService>();
builder.Services.AddScoped<ISkinTypeService, SkinTypeService>();
builder.Services.AddScoped<IRoleService, RoleService>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IAuthenticationService, AuthenticationService>();

builder.Services.AddSingleton<IJwtTokenService, JwtTokenService>();

#endregion

#region Adding Helpers

builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
#endregion

builder.Services.AddOptions<JwtOptions>().BindConfiguration(JwtOptions.Section)
    .Validate(options =>
            !string.IsNullOrWhiteSpace(options.Issuer) &&
            !string.IsNullOrWhiteSpace(options.Audience) &&
            !string.IsNullOrWhiteSpace(options.SecretKey) &&
            options.ExpirationMinutes > 0, "Invalid Jwt Configuration"
        ).ValidateOnStart();

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateLifetime = true,
        ValidateAudience = true,
        ValidateIssuerSigningKey = true,

        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        ValidAudience = builder.Configuration["Jwt:Audience"],

        RoleClaimType = ClaimTypes.Role,

        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:SecretKey"]!))
    };

    options.Events = new JwtBearerEvents
    {
        OnMessageReceived = context =>
        {
            context.Token = context.Request.Cookies["jwt-token"];
            return Task.CompletedTask;
        }
    };
});

builder.Services.AddAuthorization();
builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddRouting(options => options.LowercaseUrls = true);

var app = builder.Build();

app.UseMiddleware<GlobalExceptionHandlerMiddleware>();

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.MapGet("/", () => Results.Redirect("scalar"));
app.MapControllers();

try
{
    Log.Information("Application starting");
    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Application terminated unexpectedly {ExMessage}", ex.Message);
    throw;
}
finally
{
    Log.CloseAndFlush();
}
