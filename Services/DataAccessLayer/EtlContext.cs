using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace Services.DataAccessLayer;

public partial class EtlContext : DbContext
{
    public EtlContext()
    {
    }

    public EtlContext(DbContextOptions<EtlContext> options)
        : base(options)
    {
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            var configuration = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();

            var connectionString = configuration.GetConnectionString("EtlConnectionString");
            optionsBuilder.UseSqlite(connectionString);
        }
    }

    public virtual DbSet<Field> Fields { get; set; }

    public virtual DbSet<Link> Links { get; set; }

    public virtual DbSet<Project> Projects { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Field>(entity =>
        {
            entity.HasOne(d => d.LinkIdIfInputNavigation).WithMany(p => p.FieldLinkIdIfInputNavigations).HasForeignKey(d => d.LinkIdIfInput);

            entity.HasOne(d => d.LinkIdIfOutputNavigation).WithMany(p => p.FieldLinkIdIfOutputNavigations).HasForeignKey(d => d.LinkIdIfOutput);
        });

        modelBuilder.Entity<Link>(entity =>
        {
            entity.HasOne(d => d.Project).WithMany(p => p.Links)
                .HasForeignKey(d => d.ProjectId)
                .OnDelete(DeleteBehavior.ClientSetNull);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
