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

        // Seed initial sample data
        modelBuilder.Entity<Skill>().HasData(
            new Skill { Id = 1, Name = "C# / .NET", Category = "Backend" },
            new Skill { Id = 2, Name = "Blazor", Category = "Frontend" },
            new Skill { Id = 3, Name = "SQL", Category = "Database" }
        );
    }
}
