using Business;
using Entity;
using IBusiness;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi;
using Repository;

var builder = WebApplication.CreateBuilder(args);
var MyAllowSpecificOrigins = "_myAllowSpecificOrigins";
builder.Services.AddCors(options =>
{
    options.AddPolicy(name: MyAllowSpecificOrigins,
                      builder =>
                      {
                          builder.AllowAnyOrigin()
                                 .AllowAnyMethod()
                                 .AllowAnyHeader();
                      });
});
builder.Services.AddControllers();
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<VisitorEntryDBContext>(options =>
{
    options.UseNpgsql(connectionString);
});


builder.Services.AddScoped<IVisitorEntryRepository, VisitorEntryRepository>();
builder.Services.AddScoped<ITeamRepository, TeamRepository>(); // Önceki adımlarda oluşturulan Team Repository

builder.Services.AddScoped<IVisitorEntryBus, VisitorEntryBus>();
builder.Services.AddScoped<ITeamBus, TeamBus>();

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

// Only enable the UI in Development by default
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "My API v1");
        c.RoutePrefix = string.Empty; // serve Swagger UI at application root
    });
}

app.UseCors(MyAllowSpecificOrigins);
app.UseHttpsRedirection();
//app.UseAuthorization();
app.MapControllers();

// Minimal endpoint for quick test
app.MapGet("/", () => Results.Ok("Hello from .NET 9!"));
app.Run();


