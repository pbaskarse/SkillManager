using Microsoft.EntityFrameworkCore;

namespace SkillManager.Data;

public class Employee
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
    public ICollection<EmployeeSkill> EmployeeSkills { get; set; } = new List<EmployeeSkill>();
}

public class Skill
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public ICollection<EmployeeSkill> EmployeeSkills { get; set; } = new List<EmployeeSkill>();
}

public class EmployeeSkill
{
    public int EmployeeId { get; set; }
    public Employee Employee { get; set; } = null!;
    public int SkillId { get; set; }
    public Skill Skill { get; set; } = null!;
    public int ProficiencyLevel { get; set; } // 1 to 5
    public DateTime LastAssessed { get; set; } = DateTime.UtcNow;
}

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Employee> Employees => Set<Employee>();
    public DbSet<Skill> Skills => Set<Skill>();
    public DbSet<EmployeeSkill> EmployeeSkills => Set<EmployeeSkill>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    modelBuilder.Entity<EmployeeSkill>()
        .HasKey(es => new { es.EmployeeId, es.SkillId });

    modelBuilder.Entity<Skill>().HasData(
        // Backend (.NET)
        new Skill { Id = 1, Name = "C#", Category = "Backend" },
        new Skill { Id = 2, Name = ".NET / ASP.NET Core", Category = "Backend" },
        new Skill { Id = 3, Name = "ASP.NET Core Web API", Category = "Backend" },
        new Skill { Id = 4, Name = "Minimal APIs", Category = "Backend" },
        new Skill { Id = 5, Name = "gRPC", Category = "Backend" },
        new Skill { Id = 6, Name = "SignalR", Category = "Backend" },
        new Skill { Id = 7, Name = "xUnit / NUnit Testing", Category = "Backend" },

        // Frontend (.NET UI)
        new Skill { Id = 8, Name = "Blazor Server", Category = "Frontend" },
        new Skill { Id = 9, Name = "Blazor WebAssembly", Category = "Frontend" },
        new Skill { Id = 10, Name = "Razor Pages", Category = "Frontend" },
        new Skill { Id = 11, Name = "ASP.NET Core MVC", Category = "Frontend" },
        new Skill { Id = 12, Name = ".NET MAUI", Category = "Frontend" },
        new Skill { Id = 13, Name = "MudBlazor / Fluent UI", Category = "Frontend" },

        // Database & Data Access
        new Skill { Id = 14, Name = "Entity Framework Core", Category = "Database" },
        new Skill { Id = 15, Name = "Dapper", Category = "Database" },
        new Skill { Id = 16, Name = "LINQ", Category = "Database" },
        new Skill { Id = 17, Name = "SQL Server / T-SQL", Category = "Database" },
        new Skill { Id = 18, Name = "PostgreSQL", Category = "Database" },
        new Skill { Id = 19, Name = "SQLite", Category = "Database" }
    );
}

}
