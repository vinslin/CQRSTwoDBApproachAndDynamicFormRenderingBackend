using System;
using System.Collections.Generic;
using CQRSTwoDBApproachAndDynamicFormRenderingBackend.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace CQRSTwoDBApproachAndDynamicFormRenderingBackend.Data;

public partial class DynamicFormsDbContext : DbContext
{
    public DynamicFormsDbContext()
    {
    }

    public DynamicFormsDbContext(DbContextOptions<DynamicFormsDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<FormFieldSubmission> FormFieldSubmissions { get; set; }

    public virtual DbSet<FormInstance> FormInstances { get; set; }

    public virtual DbSet<FormsTable> FormsTables { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=.;Database=DynamicForms;Trusted_Connection=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<FormFieldSubmission>(entity =>
        {
            entity.HasKey(e => e.SubmissionId).HasName("PK__FormFiel__449EE12574F21955");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.Form).WithMany(p => p.FormFieldSubmissions)
                .HasPrincipalKey(p => p.FormGuid)
                .HasForeignKey(d => d.FormGuid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_FormFieldSubmissions_FormInstances");
        });

        modelBuilder.Entity<FormInstance>(entity =>
        {
            entity.HasKey(e => e.FormNo).HasName("PK__FormInst__FB05EF226B56F992");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.Form).WithMany(p => p.FormInstances)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_FormInstances_FormsTable");
        });

        modelBuilder.Entity<FormsTable>(entity =>
        {
            entity.HasKey(e => e.FormId).HasName("PK__FormsTab__FB05B7DD2A3F077B");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getdate())");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
