using Microsoft.EntityFrameworkCore;
using Shifter.API.Endpoints;
using Shifter.Infrastructure.Data;
using Shifter.API.Handlers;
using Shifter.Infrastructure.Auth;
using Shifter.Infrastructure.DependencyInjection;
using Shifter.API.Extensions;

var builder = WebApplication.CreateBuilder(args);

// Add Errors Logger
builder.Host.UseShifterLogging();
// Middleware for handling exceptions 
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

// Dependency Injection 
builder.Services.AddShifterServices();
builder.Services.AddShifterEmailService();
builder.Services.AddInfrastructureServices();
builder.Services.AddShifterJwt(builder.Configuration);

builder.Services.AddHttpContextAccessor();

// Identity Configuration
builder.Services.AddShifterIdentity();

// Database Configuration
builder.Services.AddDbContext<ShifterDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// Add Authentication Configuration
builder.Services.AddShifterAuthentication();

// Add endpoints
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReact", policy =>
    {
        // Must match your React origin perfectly (no trailing slash)
        policy.WithOrigins("http://localhost:5173")
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});

var app = builder.Build();

app.UseCors("AllowReact");

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

//app.MapGroup("/api/identity").MapIdentityApi<IdentityUser>();
app.MapAuthEndpoints();
app.MapEmployeesEndpoints();
app.MapSchedulerEndpoints();
app.MapTimesheetServiceEndpoints();
app.MapClientsEndpoints();
app.MapOperationsEndpoints();

// Auto-apply migrations
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<ShifterDbContext>();
    dbContext.Database.Migrate();
}

app.Run();


