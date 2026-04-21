using API.AdapterImplementations;
using API.Adapters;
using API.MapperProfiles;
using BusinessLogic.Contarct;
using BusinessLogic.ContractImplementations.StorekeeperLogic;
using BusinessLogic.ContractImplementations.WorkerLogic;
using DotNetEnv;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using BusinessLogic;
using BusinessLogic.MapperProfiles;
using BusinessLogic.Repositories.Storekeeper;
using BusinessLogic.Repositories.Worker;
using BusinessLogic.RepositoryImplementations.StorekeeperRepo;
using BusinessLogic.RepositoryImplementations.WorkerRepo;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

Env.Load();

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddSwaggerGen(c => {
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "OpenApi", Version = "v1" });
});

builder.Logging.AddSerilog(new LoggerConfiguration().ReadFrom.Configuration(builder.Configuration).CreateLogger());

builder.Services.AddAutoMapper(cfg => {
    cfg.AddMaps(new[] {
        typeof(RepoRequirementProfile),
        typeof(ApiRequirementProfile)
    });
});


var connectionString = builder.Configuration.GetConnectionString("ManualConnection");
Console.WriteLine(connectionString);

builder.Services.AddTransient(provider => new ApplicationDbContext(connectionString!));

builder.Services.AddTransient<IRequirementAdapter, RequirementAdapter>();
builder.Services.AddTransient<IRequirementContract, RequirementContract>();
builder.Services.AddTransient<IRequirementRepository, RequirementRepository>();

builder.Services.AddTransient<IProductAdapter, ProductAdapter>();
builder.Services.AddTransient<IProductContract, ProductContract>();
builder.Services.AddTransient<IProductRepository, ProductRepository>();

builder.Services.AddTransient<IMachineAdapter, MachineAdapter>();
builder.Services.AddTransient<IMachineContract, MachineContract>();
builder.Services.AddTransient<IMachineRepository, MachineRepository>();

builder.Services.AddTransient<IStorekeeperAdapter, StorekeeperAdapter>();
builder.Services.AddTransient<IStorekeeperContract, StorekeeperContract>();
builder.Services.AddTransient<IStorekeeperRepository, StorekeeperRepository>();



builder.Services.AddTransient<IWorkpieceAdapter, WorkpieceAdapter>();
builder.Services.AddTransient<IWorkpieceContract, WorkpieceContract>();
builder.Services.AddTransient<IWorkpieceRepository, WorkpieceRepository>();

builder.Services.AddTransient<IProductionAdapter, ProductionAdapter>();
builder.Services.AddTransient<IProductionContract, ProductionContract>();
builder.Services.AddTransient<IProductionRepository, ProductionRepository>();

builder.Services.AddTransient<IStepExecutionAdapter, StepExecutionAdapter>();
builder.Services.AddTransient<IStepExecutionContract, StepExecutionContract>();
builder.Services.AddTransient<IStepExecutionRepository, StepExecutionRepository>();

builder.Services.AddTransient<IWorkerAdapter, WorkerAdapter>();
builder.Services.AddTransient<IWorkerContract, WorkerContract>();
builder.Services.AddTransient<IWorkerRepository, WorkerRepository>();


var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    dbContext.Database.Migrate();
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