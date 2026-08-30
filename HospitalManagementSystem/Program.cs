using FluentValidation;
using HospitalManagementSystem.Data;
using HospitalManagementSystem.Filters;
using HospitalManagementSystem.Mappers;
using HospitalManagementSystem.Middlewares;
using HospitalManagementSystem.Repository;
using HospitalManagementSystem.Repository.Interfaces;
using HospitalManagementSystem.Services;
using HospitalManagementSystem.Services.Interfaces;
using HospitalManagementSystem.Swagger;
using Microsoft.AspNetCore.Authentication.JwtBearer;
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

builder.Services.AddControllers(options =>
{
    options.Filters.Add<ValidationFilter>();
})
.ConfigureApiBehaviorOptions(options =>
{
    options.SuppressModelStateInvalidFilter = true;
})
.AddJsonOptions(options =>
{
    options.JsonSerializerOptions.Converters.Add(
        new JsonStringEnumConverter());
});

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

builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")
    );
});

builder.Services.AddScoped<IUserRepo, UserRepo>();
builder.Services.AddScoped<IDepartmentRepo, DepartmentRepo>();
builder.Services.AddScoped<IDoctorRepository, DoctorRepo>();
builder.Services.AddScoped<IDoctorSchedulesRepo, DoctorSchedulesRepo>();
builder.Services.AddScoped<IMedicalRecordRepo, MedicalRecordRepo>();
builder.Services.AddScoped<IPatientRepo, PatientRepo>();
builder.Services.AddScoped<IReceptionistRepo, ReceptionistRepo>();
builder.Services.AddScoped<IAdminRepo, AdminRepo>();
builder.Services.AddScoped<IBookingRepo, BookingRepo>();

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

builder.Services.AddScoped<ValidationFilter>();

builder.Services.AddValidatorsFromAssemblyContaining<Program>();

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

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,

            ValidIssuer = builder.Configuration["Jwt:Issuer"],

            ValidAudience = builder.Configuration["Jwt:Audience"],

            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(
                    builder.Configuration["Jwt:Key"]!
                )
            )
        };
    });

builder.Services.AddAuthorization();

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

builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode =
        StatusCodes.Status429TooManyRequests;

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

    options.AddFixedWindowLimiter(
        "Login",
        limiterOptions =>
        {
            limiterOptions.PermitLimit = 5;
            limiterOptions.Window = TimeSpan.FromMinutes(1);
            limiterOptions.QueueLimit = 0;
        });

    options.AddPolicy(
        "general",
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

    options.OnRejected = async (
        context,
        cancellationToken) =>
    {
        var response = context.HttpContext.Response;

        response.StatusCode =
            StatusCodes.Status429TooManyRequests;

        response.ContentType =
            "application/problem+json";

        if (context.Lease.TryGetMetadata(
            MetadataName.RetryAfter,
            out var retryAfter))
        {
            response.Headers.RetryAfter =
                ((int)retryAfter.TotalSeconds).ToString();
        }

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

builder.Services.AddOpenApi();

var app = builder.Build();

app.UseMiddleware<GlobalMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.MapSwaggerUI();
}

app.UseHttpsRedirection();

app.UseCors("AllowFrontend");

app.UseAuthentication();

app.UseAuthorization();

app.UseRateLimiter();

app.MapControllers();

app.Run();