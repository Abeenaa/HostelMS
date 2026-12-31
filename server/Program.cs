using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;
using HostelManagementSystem.Data;
using HostelManagementSystem.Helpers;

var builder = WebApplication.CreateBuilder(args);

var configuration = builder.Configuration;
var jwtSettings = configuration.GetSection("JwtSettings");
var secretKey = jwtSettings["SecretKey"] ?? throw new InvalidOperationException("JWT SecretKey is not configured");

builder.Services.AddDbContext<HostelDbContext>(options =>
    options.UseSqlServer(
        configuration.GetConnectionString("DefaultConnection"),
        sqlOptions => sqlOptions.EnableRetryOnFailure()
    )
);

builder.Services.AddSingleton(sp => new JwtHelper(
    secretKey,
    jwtSettings["Issuer"] ?? "HostelManagementSystem",
    jwtSettings["Audience"] ?? "HostelManagementUsers",
    int.Parse(jwtSettings["ExpirationHours"] ?? "24")
));

builder.Services.AddScoped<HostelManagementSystem.Services.Interfaces.IAuthService, HostelManagementSystem.Services.AuthService>();
builder.Services.AddScoped<HostelManagementSystem.Services.Interfaces.IUserService, HostelManagementSystem.Services.UserService>();
builder.Services.AddScoped<HostelManagementSystem.Services.Interfaces.IRoomTypeService, HostelManagementSystem.Services.RoomTypeService>();
builder.Services.AddScoped<HostelManagementSystem.Services.Interfaces.IHostelService, HostelManagementSystem.Services.HostelService>();
builder.Services.AddScoped<HostelManagementSystem.Services.Interfaces.IBlockService, HostelManagementSystem.Services.BlockService>();
builder.Services.AddScoped<HostelManagementSystem.Services.Interfaces.IRoomService, HostelManagementSystem.Services.RoomService>();
builder.Services.AddScoped<HostelManagementSystem.Services.Interfaces.IApplicationService, HostelManagementSystem.Services.ApplicationService>();

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(secretKey)),
        ValidateIssuer = true,
        ValidIssuer = jwtSettings["Issuer"],
        ValidateAudience = true,
        ValidAudience = jwtSettings["Audience"],
        ValidateLifetime = true,
        ClockSkew = TimeSpan.Zero
    };
});

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("Administrator", policy => policy.RequireRole("Administrator"));
    options.AddPolicy("Warden", policy => policy.RequireRole("Warden"));
    options.AddPolicy("Student", policy => policy.RequireRole("Student"));
    options.AddPolicy("AdminOrWarden", policy => policy.RequireRole("Administrator", "Warden"));
});

builder.Services.AddControllers();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReactApp", policy =>
    {
        policy.WithOrigins("http://localhost:3000", "http://localhost:5173")
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Hostel Management System API",
        Version = "v1",
        Description = "ASP.NET Core Web API for managing student hostel operations",
        Contact = new OpenApiContact
        {
            Name = "Haramaya University - Software Engineering",
            Email = "support@hostel.edu.et"
        }
    });
    
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "JWT Authorization header using the Bearer scheme. Enter 'Bearer' [space] and then your token in the text input below.",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });
    
    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<HostelDbContext>();
        DbInitializer.Initialize(context);
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "An error occurred while seeding the database.");
    }
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "Hostel Management API v1");
        options.RoutePrefix = "swagger";
    });
}

app.UseHttpsRedirection();

app.UseCors("AllowReactApp");

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.MapGet("/", () => new
{
    message = "Hostel Management System API",
    version = "1.0",
    swagger = "/swagger",
    status = "Running"
});

app.Run();
