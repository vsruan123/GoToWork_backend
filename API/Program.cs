using API.AdapterImplementations;
using API.Adapters;
using API.Auth;
using API.Mail;
using API.MapperProfiles.StorekeeperProfile;
using BusinessLogic.Contarct;
using BusinessLogic.ContractImplementations.StorekeeperLogic;
using BusinessLogic.ContractImplementations.WorkerLogic;
using BusinessLogic.DTO.StorekeeperDTO;
using BusinessLogic.DTO.WorkerDTO;
using BusinessLogic.Repositories.Storekeeper;
using BusinessLogic.Repositories.Worker;
using BusinessLogic.RepositoryImplementations.StorekeeperRepo;
using BusinessLogic.RepositoryImplementations.WorkerRepo;
using DotNetEnv;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Report.ReportService;
using Repository;
using Repository.MapperProfiles.StorekeeperProfile;
using Repository.RepositoryImplementations.StorekeeperRepo;
using Repository.RepositoryImplementations.WorkerRepo;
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

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = AuthOption.ISSUER,
            ValidateAudience = true,
            ValidAudience = AuthOption.AUDIENCE,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = AuthOption.GetSymmetricSecurityKey(),
            ValidateLifetime = true,
        };

        options.Events = new JwtBearerEvents
        {
            OnMessageReceived = context =>
            {
                string token = string.Empty;
                context.Request.Cookies.TryGetValue("access_token", out token);
                if (!string.IsNullOrEmpty(token))
                    context.Token = token;
                return Task.CompletedTask;
            }
        };
    });

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("storekeeper", policy =>
    {
        policy.RequireAuthenticatedUser();
        policy.RequireRole("storekeeper");

    });
    options.AddPolicy("worker", policy =>
    {
        policy.RequireAuthenticatedUser();
        policy.RequireRole("worker");
    });
});

const string CorsPolicyName = "CorsPoliryAllOriginAllow";

builder.Services.AddCors(options =>
{
    options.AddPolicy(name: CorsPolicyName,
        policy =>
        {
            policy
            .WithOrigins("http://localhost:5173")
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials();
        });
});

var connectionString = builder.Configuration.GetConnectionString("ManualConnection");
builder.Services.AddTransient(provider => {
    return new ApplicationDbContext(connectionString!);
});

var server = Env.GetString("mail_server");
var port = Env.GetInt("mail_port");
var address = Env.GetString("mail_address");
var pass = Env.GetString("mail_password");
builder.Services.AddTransient<IMailService>(provider => {
    return new MailService(server, port, address, pass);
});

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
builder.Services.AddTransient<IPasswordHasher<RepositoryStorekeeperDTO>, PasswordHasher<RepositoryStorekeeperDTO>>();


builder.Services.AddTransient<IProductionProductRepository, ProductionProductRepository>();
builder.Services.AddTransient<IMachineProductionRepository, MachineProductionRepository>();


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
builder.Services.AddTransient<IPasswordHasher<RepositoryWorkerDTO>, PasswordHasher<RepositoryWorkerDTO>>();

builder.Services.AddTransient<IReportService, ReportService>();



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

app.UseCors(CorsPolicyName);

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();

public partial class Program { }