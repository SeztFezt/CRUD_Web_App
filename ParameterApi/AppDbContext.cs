using Microsoft.EntityFrameworkCore;
namespace ParameterApi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Parameter> Parameters { get; set; }
    public DbSet<Method> Methods { get; set; }
    public DbSet<SampleType> SampleTypes { get; set; }
    public DbSet<Analysis> Analyses { get; set; }


    protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    modelBuilder.Entity<Parameter>(entity =>
    {
        entity.ToTable("m_ca_parameters");

        entity.Property(e => e.Id).HasColumnName("id");
        entity.Property(e => e.CreatedBy).HasColumnName("created_by");
        entity.Property(e => e.CreatedOn).HasColumnName("created_on");
        entity.Property(e => e.LastUpdatedBy).HasColumnName("last_updated_by");
        entity.Property(e => e.LastUpdatedOn).HasColumnName("last_updated_on");
        entity.Property(e => e.IsActive).HasColumnName("is_active");
        entity.Property(e => e.Code).HasColumnName("code");
        entity.Property(e => e.Description).HasColumnName("description");
    });

    modelBuilder.Entity<Method>(entity =>
    {
        entity.ToTable("m_ca_methods");

        entity.Property(e => e.Id).HasColumnName("id");
        entity.Property(e => e.CreatedBy).HasColumnName("created_by");
        entity.Property(e => e.CreatedOn).HasColumnName("created_on");
        entity.Property(e => e.LastUpdatedBy).HasColumnName("last_updated_by");
        entity.Property(e => e.LastUpdatedOn).HasColumnName("last_updated_on");
        entity.Property(e => e.IsActive).HasColumnName("is_active");
        entity.Property(e => e.Code).HasColumnName("code");
        entity.Property(e => e.Description).HasColumnName("description");
    });

    modelBuilder.Entity<SampleType>(entity =>
    {
        entity.ToTable("m_ca_sample_types");

        entity.Property(e => e.Id).HasColumnName("id");
        entity.Property(e => e.CreatedBy).HasColumnName("created_by");
        entity.Property(e => e.CreatedOn).HasColumnName("created_on");
        entity.Property(e => e.LastUpdatedBy).HasColumnName("last_updated_by");
        entity.Property(e => e.LastUpdatedOn).HasColumnName("last_updated_on");
        entity.Property(e => e.IsActive).HasColumnName("is_active");
        entity.Property(e => e.Code).HasColumnName("code");
        entity.Property(e => e.Description).HasColumnName("description");
    });
}


}
