using API.AdapterImplementations;
using API.Adapters;
using BusinessLogic.Contarct;
using BusinessLogic.ContractImplementations;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.OpenApi.Models;
using Repository;
using Repository.MapperProfiles;
using Repository.Repositories.Storekeeper;
using Repository.RepositoryImplementations;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddSwaggerGen(c => {
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "OpenApi", Version = "v1" });
});

builder.Logging.AddSerilog(new LoggerConfiguration().ReadFrom.Configuration(builder.Configuration).CreateLogger());

builder.Services.AddAutoMapper(cfg => {
    cfg.AddMaps(typeof(RequirementProfile));
});


var connectionString = builder.Configuration.GetConnectionString("ManualConnection");

builder.Services.AddTransient(provider => new ApplicationDbContext(connectionString!));

builder.Services.AddTransient<IRequirementAdapter, RequirementAdapter>();
builder.Services.AddTransient<IRequirementContarct, RequirementContarct>();
builder.Services.AddTransient<IRequirementRepository, RequirementRepository>();

builder.Services.AddTransient<IProductAdapter, ProductAdapter>();
//builder.Services.AddTransient<IRequirementContarct, RequirementContarct>();
//builder.Services.AddTransient<IRequirementContarct, RequirementContarct>();


var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    dbContext.Database.EnsureCreated();
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();

public partial class Program { }