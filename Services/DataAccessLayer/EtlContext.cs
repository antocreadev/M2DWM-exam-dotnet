using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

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
