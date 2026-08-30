using FluentValidation;
using HospitalManagementSystem.Data;
using HospitalManagementSystem.Filters;
using HospitalManagementSystem.Mappers;
using HospitalManagementSystem.Middlewares;
using HospitalManagementSystem.Models;
using HospitalManagementSystem.Repository;
using HospitalManagementSystem.Repository.Interfaces;
using HospitalManagementSystem.Services;
using HospitalManagementSystem.Services.Interfaces;
using HospitalManagementSystem.Swagger;

using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;

using System.Security.Claims;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.RateLimiting;


var builder = WebApplication.CreateBuilder(args);


// ============================================================
// 1. Controllers
// ============================================================

builder.Services.AddControllers(options =>
{
    options.Filters.Add<ValidationFilter>();
})
.ConfigureApiBehaviorOptions(options =>
{
    // We handle validation ourselves using ValidationFilter
    options.SuppressModelStateInvalidFilter = true;
})
.AddJsonOptions(options =>
{
    // Serialize enums as strings instead of numbers
    options.JsonSerializerOptions.Converters.Add(
        new JsonStringEnumConverter());
});


// ============================================================
// 2. Swagger
// ============================================================

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Hospital Management System API",
        Version = "v1"
    });

    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter your JWT token"
    });

    options.OperationFilter<AuthorizeCheckOperationFilter>();
});


// ============================================================
// 3. Database
// ============================================================

builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")
    );
});


// ============================================================
// 4. Repositories
// ============================================================

builder.Services.AddScoped<IUserRepo, UserRepo>();
builder.Services.AddScoped<IDepartmentRepo, DepartmentRepo>();
builder.Services.AddScoped<IDoctorRepository, DoctorRepo>();
builder.Services.AddScoped<IDoctorSchedulesRepo, DoctorSchedulesRepo>();
builder.Services.AddScoped<IMedicalRecordRepo, MedicalRecordRepo>();
builder.Services.AddScoped<IPatientRepo, PatientRepo>();
builder.Services.AddScoped<IReceptionistRepo, ReceptionistRepo>();
builder.Services.AddScoped<IAdminRepo, AdminRepo>();
builder.Services.AddScoped<IBookingRepo, BookingRepo>();


// ============================================================
// 5. Services
// ============================================================

builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IUserServices, UserService>();
builder.Services.AddScoped<IDepartmentServices, DepartmentServices>();
builder.Services.AddScoped<IDoctorServices, DoctorServices>();
builder.Services.AddScoped<IPatientServices, PatientServices>();
builder.Services.AddScoped<IReceptionistServices, ReceptionistServices>();
builder.Services.AddScoped<IMedicalRecordServices, MedicalRecordServices>();
builder.Services.AddScoped<IDoctorSchedulesServices, DoctorSchedulesServices>();
builder.Services.AddScoped<IAdminService, AdminServices>();
builder.Services.AddScoped<IBookingServices, BookingServices>();
builder.Services.AddScoped<PasswordHasher<User>>();


// ============================================================
// 6. Filters
// ============================================================

builder.Services.AddScoped<ValidationFilter>();


// ============================================================
// 7. FluentValidation
// ============================================================

builder.Services.AddValidatorsFromAssemblyContaining<Program>();


// ============================================================
// 8. AutoMapper
// ============================================================

builder.Services.AddAutoMapper(cfg =>
{
    cfg.AddProfile<BookingMapper>();
    cfg.AddProfile<DepartmentMapper>();
    cfg.AddProfile<UserMapping>();
    cfg.AddProfile<DoctorMapper>();
    cfg.AddProfile<PatientMapper>();
    cfg.AddProfile<MedicalRecordMapper>();
    cfg.AddProfile<ReceptionistMapper>();
    cfg.AddProfile<DoctorSchedulesMapper>();

}, AppDomain.CurrentDomain.GetAssemblies());


// ============================================================
// 9. Authentication - JWT
// ============================================================

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters =
            new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,

                ValidIssuer =
                    builder.Configuration["Jwt:Issuer"],

                ValidAudience =
                    builder.Configuration["Jwt:Audience"],

                IssuerSigningKey =
                    new SymmetricSecurityKey(
                        Encoding.UTF8.GetBytes(
                            builder.Configuration["Jwt:Key"]!
                        )
                    )
            };
    });


// ============================================================
// 10. Authorization
// ============================================================

builder.Services.AddAuthorization();


// ============================================================
// 11. CORS
// ============================================================

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy
            .WithOrigins(
                "https://localhost:7035",
                "http://localhost:5188"
            )
            .AllowAnyMethod()
            .AllowAnyHeader()
            .AllowCredentials();
    });
});


// ============================================================
// 12. Rate Limiting
// ============================================================

builder.Services.AddRateLimiter(options =>
{
    // --------------------------------------------------------
    // Default rejection status
    // --------------------------------------------------------

    options.RejectionStatusCode =
        StatusCodes.Status429TooManyRequests;


    // --------------------------------------------------------
    // Global Rate Limiter
    //
    // Authenticated user  -> User ID
    // Anonymous user      -> IP Address
    //
    // 60 requests / minute
    // --------------------------------------------------------

    options.GlobalLimiter =
        PartitionedRateLimiter.Create<HttpContext, string>(
            httpContext =>
            {
                string key;

                if (httpContext.User.Identity?.IsAuthenticated == true)
                {
                    key =
                        httpContext.User.FindFirst(
                            ClaimTypes.NameIdentifier
                        )?.Value
                        ?? "authenticated-user";
                }
                else
                {
                    key =
                        httpContext.Connection.RemoteIpAddress
                            ?.ToString()
                        ?? "anonymous";
                }

                return RateLimitPartition.GetFixedWindowLimiter(
                    key,
                    _ => new FixedWindowRateLimiterOptions
                    {
                        PermitLimit = 60,

                        Window = TimeSpan.FromMinutes(1),

                        QueueLimit = 0
                    });
            });


    // --------------------------------------------------------
    // Login Rate Limiter
    //
    // 5 login requests / minute
    // --------------------------------------------------------
    options.AddFixedWindowLimiter(
        "Login",
        limiterOptions =>
        {
            limiterOptions.PermitLimit = 5;

            limiterOptions.Window =
                TimeSpan.FromMinutes(1);

            limiterOptions.QueueLimit = 0;
        });

    options.AddFixedWindowLimiter(
        "general",
        limiterOptions =>
        {
            limiterOptions.PermitLimit = 100;

            limiterOptions.Window =
                TimeSpan.FromMinutes(1);

            limiterOptions.QueueLimit = 0;
        });


    // --------------------------------------------------------
    // Rejected Request
    // --------------------------------------------------------

    options.OnRejected = async (
        context,
        cancellationToken) =>
    {
        var response = context.HttpContext.Response;

        response.StatusCode =
            StatusCodes.Status429TooManyRequests;

        response.ContentType =
            "application/problem+json";


        // ----------------------------------------------------
        // Retry-After Header
        // ----------------------------------------------------

        if (context.Lease.TryGetMetadata(
                MetadataName.RetryAfter,
                out var retryAfter))
        {
            response.Headers.RetryAfter =
                ((int)retryAfter.TotalSeconds)
                .ToString();
        }


        // ----------------------------------------------------
        // RFC 9457 ProblemDetails
        // ----------------------------------------------------

        var problemDetails = new ProblemDetails
        {
            Type = "https://www.rfc-editor.org/rfc/rfc9457",
            Title = "Too Many Requests",
            Status = StatusCodes.Status429TooManyRequests,
            Detail =
                "Too many requests. Please try again later.",
            Instance =
                context.HttpContext.Request.Path
        };


        await response.WriteAsJsonAsync(
            problemDetails,
            cancellationToken);
    };
});


// ============================================================
// 13. OpenAPI
// ============================================================

builder.Services.AddOpenApi();


// ============================================================
// Build Application
// ============================================================

var app = builder.Build();


// ============================================================
// Middleware Pipeline
// ============================================================


// 14. Global Exception Middleware
// Must be early so it can catch exceptions
// from the following middleware/controllers.

app.UseMiddleware<GlobalMiddleware>();


// ============================================================
// 15. Swagger
// ============================================================

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();

    app.MapSwaggerUI();
}


// ============================================================
// 16. HTTPS
// ============================================================

app.UseHttpsRedirection();


// ============================================================
// 17. CORS
// ============================================================

app.UseCors("AllowFrontend");


// ============================================================
// 18. Authentication
// ============================================================

app.UseAuthentication();


// ============================================================
// 19. Authorization
// ============================================================

app.UseAuthorization();


// ============================================================
// 20. Rate Limiting
// ============================================================

app.UseRateLimiter();


// ============================================================
// 21. Controllers / Endpoints
// ============================================================

app.MapControllers();


// ============================================================
// Run
// ============================================================

app.Run();