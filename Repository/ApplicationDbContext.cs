using Microsoft.EntityFrameworkCore;
using Repository.Domain.Storekeeper;
using Repository.Domain.Worker;


namespace Repository;

public class ApplicationDbContext : DbContext
{
    private string _connectionString = string.Empty;

    public ApplicationDbContext() {
    
    }

    public ApplicationDbContext(string connectionString)
    {
        _connectionString = connectionString;
    }

    public DbSet<Worker> Workers { get; set; }
    public DbSet<StepExecution> StepExecutions { get; set; }
    public DbSet<Workpiece> Workpieces { get; set; }
    public DbSet<Production> Productions { get; set; }
    public DbSet<ProductionWorkpiece> ProductionWorkpieces { get; set; }
    public DbSet<ProductionProduct> ProductionProducts { get; set; }


    public DbSet<Storekeeper> Storekeepers { get; set; }
    public DbSet<Machine> Machines { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<ProductMachine> ProductMachines { get; set; }
    public DbSet<Requirement> Requirements { get; set; }
    public DbSet<MachineProduction> MachineProductions { get; set; }




    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);


        modelBuilder.Entity<Production>()
            .Property(e => e.DateCreation)
            .HasDefaultValueSql("NOW()");
        modelBuilder.Entity<Machine>()
            .Property(e => e.DateCreation)
            .HasDefaultValueSql("NOW()");



        modelBuilder.Entity<Requirement>()
            .Navigation(p => p.Storekeeper)
            .AutoInclude();

        modelBuilder.Entity<Requirement>()
            .Navigation(p => p.Product)
            .AutoInclude();

        modelBuilder.Entity<Product>()
            .Navigation(p => p.Storekeeper)
            .AutoInclude();

        modelBuilder.Entity<Product>()
            .Navigation(p => p.ProductMachines)
            .AutoInclude();

        modelBuilder.Entity<ProductMachine>()
            .Navigation(p => p.Machine)
            .AutoInclude();

        modelBuilder.Entity<Machine>()
            .Navigation(p => p.Storekeeper)
            .AutoInclude();

        modelBuilder.Entity<Machine>()
            .Navigation(p => p.MachineProduction)
            .AutoInclude();



        modelBuilder.Entity<StepExecution>()
            .Navigation(p => p.Worker)
            .AutoInclude();

        modelBuilder.Entity<StepExecution>()
            .Navigation(p => p.Production)
            .AutoInclude();

        modelBuilder.Entity<Production>()
            .Navigation(p => p.Worker)
            .AutoInclude();

        modelBuilder.Entity<Production>()
            .Navigation(p => p.ProductionWorkpieces)
            .AutoInclude();

        modelBuilder.Entity<Production>()
            .Navigation(p => p.ProductionProducts)
            .AutoInclude();

        modelBuilder.Entity<ProductionWorkpiece>()
            .Navigation(p => p.Workpiece)
            .AutoInclude();

        modelBuilder.Entity<Workpiece>()
            .Navigation(p => p.Worker)
            .AutoInclude();


        modelBuilder.Entity<ProductionProduct>()
            .HasKey(pp => new { pp.ProductionId, pp.ProductId });

        modelBuilder.Entity<MachineProduction>()
            .HasKey(pp => new { pp.ProductionId, pp.MachineId });

        modelBuilder.Entity<ProductionWorkpiece>()
            .HasKey(pw => new { pw.ProductionId, pw.WorkpieceId });

        modelBuilder.Entity<ProductMachine>()
            .HasKey(pm => new { pm.ProductId, pm.MachineId });


        modelBuilder.Entity<Worker>()
            .HasIndex(w => w.Login)
            .IsUnique();

        modelBuilder.Entity<Worker>()
            .HasIndex(w => w.Email)
            .IsUnique();

        modelBuilder.Entity<Storekeeper>()
            .HasIndex(s => s.Login)
            .IsUnique();

        modelBuilder.Entity<Storekeeper>()
            .HasIndex(s => s.Email)
            .IsUnique();


        modelBuilder.Entity<Production>()
            .HasIndex(p => p.ProductionNumber)
            .IsUnique();

        modelBuilder.Entity<Workpiece>()
            .HasIndex(p => p.Name)
            .IsUnique();

        modelBuilder.Entity<StepExecution>()
            .HasIndex(p => p.Name)
            .IsUnique();

        modelBuilder.Entity<Product>()
            .HasIndex(p => p.ProductNumber)
            .IsUnique();

        modelBuilder.Entity<Product>()
            .HasIndex(p => p.Name)
            .IsUnique();

        modelBuilder.Entity<Machine>()
            .HasIndex(m => m.SerialNumber)
            .IsUnique();

        modelBuilder.Entity<Requirement>()
            .HasIndex(p => p.Title)
            .IsUnique();
    }

    public void SetupPsql()
    {
        AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);
        AppContext.SetSwitch("Npgsql.DisableDateTimeInfinityConversions", true);
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        SetupPsql();
        optionsBuilder.UseNpgsql(_connectionString, o => o.SetPostgresVersion(12, 2));
        base.OnConfiguring(optionsBuilder);
    }
}
