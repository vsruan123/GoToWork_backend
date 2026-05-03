using API.AdapterImplementations;
using API.Adapters;
using API.Auth;
using API.Mail;
using API.MapperProfiles;
using API.MapperProfiles.StorekeeperProfile;
using BusinessLogic.Contarct;
using BusinessLogic.ContractImplementations.StorekeeperLogic;
using BusinessLogic.ContractImplementations.WorkerLogic;
using BusinessLogic.DTO.StorekeeperDTO;
using BusinessLogic.DTO.WorkerDTO;
using BusinessLogic.Repositories;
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
using Repository.RepositoryImplementations;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

Env.Load();

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddOpenApi();

builder.Services.AddSwaggerGen(c => {
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "OpenApi", Version = "v1" });
});

builder.Logging.AddSerilog(new LoggerConfiguration().ReadFrom.Configuration(builder.Configuration).CreateLogger());

builder.Services.AddAutoMapper(cfg => {
    cfg.AddMaps(new[] {
        typeof(RepoRequirementProfile),
        typeof(ApiRequirementProfile),
        typeof(RepoMachineProductionProfile),
        typeof(ApiMachineProductionProfile)
    });
});

// JWT Authentication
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

// Authorization policies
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

// Database configuration
var connectionString = builder.Configuration.GetConnectionString("ManualConnection");

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(connectionString, npgsqlOptions =>
        npgsqlOptions.SetPostgresVersion(12, 2)));

AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", false);
AppContext.SetSwitch("Npgsql.DisableDateTimeInfinityConversions", false);

var server = Env.GetString("mail_server");
var port = Env.GetInt("mail_port");
var address = Env.GetString("mail_address");
var pass = Env.GetString("mail_password");
builder.Services.AddTransient<IMailService>(provider => {
    return new MailService(server, port, address, pass);
});

builder.Services.AddScoped<IRequirementRepository, RequirementRepository>();
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<IMachineRepository, MachineRepository>();
builder.Services.AddScoped<IStorekeeperRepository, StorekeeperRepository>();
builder.Services.AddScoped<IProductionProductRepository, ProductionProductRepositor>();
builder.Services.AddScoped<IWorkpieceRepository, WorkpieceRepository>();
builder.Services.AddScoped<IProductionRepository, ProductionRepository>();
builder.Services.AddScoped<IStepExecutionRepository, StepExecutionRepository>();
builder.Services.AddScoped<IWorkerRepository, WorkerRepository>();
builder.Services.AddScoped<IMachineProductionRepository, MachineProductionRepository>();

builder.Services.AddScoped<IRequirementContract, RequirementContract>();
builder.Services.AddScoped<IProductContract, ProductContract>();
builder.Services.AddScoped<IMachineContract, MachineContract>();
builder.Services.AddScoped<IStorekeeperContract, StorekeeperContract>();
builder.Services.AddScoped<IWorkpieceContract, WorkpieceContract>();
builder.Services.AddScoped<IProductionContract, ProductionContract>();
builder.Services.AddScoped<IStepExecutionContract, StepExecutionContract>();
builder.Services.AddScoped<IWorkerContract, WorkerContract>();

builder.Services.AddScoped<IRequirementAdapter, RequirementAdapter>();
builder.Services.AddScoped<IProductAdapter, ProductAdapter>();
builder.Services.AddScoped<IMachineAdapter, MachineAdapter>();
builder.Services.AddScoped<IStorekeeperAdapter, StorekeeperAdapter>();
builder.Services.AddScoped<IWorkpieceAdapter, WorkpieceAdapter>();
builder.Services.AddScoped<IProductionAdapter, ProductionAdapter>();
builder.Services.AddScoped<IStepExecutionAdapter, StepExecutionAdapter>();
builder.Services.AddScoped<IWorkerAdapter, WorkerAdapter>();

builder.Services.AddScoped<IPasswordHasher<RepositoryStorekeeperDTO>, PasswordHasher<RepositoryStorekeeperDTO>>();
builder.Services.AddScoped<IPasswordHasher<RepositoryWorkerDTO>, PasswordHasher<RepositoryWorkerDTO>>();

builder.Services.AddScoped<IReportService, ReportService>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();

    try
    {
        logger.LogInformation("Checking database migrations...");

        var pendingMigrations = dbContext.Database.GetPendingMigrations().ToList();

        if (pendingMigrations.Any())
        {
            logger.LogInformation("Applying pending migrations: {Migrations}", string.Join(", ", pendingMigrations));
            dbContext.Database.Migrate();
            logger.LogInformation("Migrations applied successfully.");
        }
        else
        {
            logger.LogInformation("No pending migrations. Checking if database exists...");

            if (dbContext.Database.CanConnect())
            {
                logger.LogInformation("Database already exists and is up to date.");
            }
            else
            {
                logger.LogWarning("Database doesn't exist. Creating database with all tables...");
                dbContext.Database.EnsureCreated();
                logger.LogInformation("Database created successfully.");
            }
        }
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "An error occurred while migrating the database.");

        try
        {
            logger.LogInformation("Attempting to create database using EnsureCreated...");
            dbContext.Database.EnsureCreated();
            logger.LogInformation("Database created successfully using EnsureCreated.");
        }
        catch (Exception innerEx)
        {
            logger.LogError(innerEx, "Failed to create database. The application will continue but database operations may fail.");
        }
    }
}

// Configure pipeline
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