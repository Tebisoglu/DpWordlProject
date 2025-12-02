using Business; 
using Entity;
using IBusiness;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi;
using Repository;

var builder = WebApplication.CreateBuilder(args);
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<VisitorEntryDBContext>(options =>
{
    options.UseNpgsql(connectionString);
});


builder.Services.AddScoped<IVisitorEntryRepository, VisitorEntryRepository>();
builder.Services.AddScoped<ITeamRepository, TeamRepository>(); // Önceki adımlarda oluşturulan Team Repository

builder.Services.AddScoped<IVisitorEntryBus, VisitorEntryBus>();
builder.Services.AddScoped<ITeamBus, TeamBus>();

// Register controllers for Web API
builder.Services.AddControllers();

// Optional: enable OpenAPI/Swagger (install Swashbuckle.AspNetCore via NuGet)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "My API",
        Version = "v1",
        Description = "A simple .NET 9 Web API"
    });

    // Optional: include XML comments (enable XML doc in project settings or csproj)
    var xmlFile = $"{AppDomain.CurrentDomain.FriendlyName}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    if (File.Exists(xmlPath))
    {
        c.IncludeXmlComments(xmlPath);
    }
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

// Simple minimal endpoint
app.MapGet("/", () => Results.Ok("Hello from .NET 9.0"));

app.Run();