using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using StMary.Models;
using StMary.Models.AdmissionForm;
using Author = StMary.Models.Author;

namespace StMary.Data;

public class ApplicationDbContext : IdentityDbContext<MyUser, MyRole, int>
{

    public DbSet<Content> Contents { get; set; }
    public DbSet<AdmissionForm> AdmissionForms { get; set; }
    public DbSet<Pupil> Pupils { get; set; }
    public DbSet<Parent> Parents { get; set; }
    public DbSet<AdmissionFormView> AdmissionsFormView { get; set; }
    public DbSet<SchoolEvent> SchoolEvents { get; set; }
    public DbSet<Author> Authors { get; set; }
    public DbSet<Article> Articles { get; set; }
    public DbSet<Note> Notes { get; set; }
    public DbSet<Activity> Activities { get; set; }
    public DbSet<Benefit> Benefits { get; set; }
    public DbSet<Schedule> Schedules { get; set; }


    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.HasDefaultSchema("stmary");
        modelBuilder.Entity<AdmissionFormView>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vwAdmissionForms");
        });
    }
}
