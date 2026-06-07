using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace DALByEFCore.Models;

public partial class MמחשביםלאמתוגברשנהבתלמידותהניCYedidimSolutionVolunteerdbMdfContext : DbContext
{
    public MמחשביםלאמתוגברשנהבתלמידותהניCYedidimSolutionVolunteerdbMdfContext()
    {
    }

    public MמחשביםלאמתוגברשנהבתלמידותהניCYedidimSolutionVolunteerdbMdfContext(DbContextOptions<MמחשביםלאמתוגברשנהבתלמידותהניCYedidimSolutionVolunteerdbMdfContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Call> Calls { get; set; }

    public virtual DbSet<Category> Categories { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=\"M:\\!!מחשבים לא מתוגבר שנה ב\\תלמידות\\הני\\C#\\YEDIDIM_SOLUTION\\VOLUNTEERDB.MDF\";Integrated Security=True;Connect Timeout=30;Encrypt=False;Trust Server Certificate=False;Application Intent=ReadWrite;Multi Subnet Failover=False");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Call>(entity =>
        {
            entity.HasKey(e => e.CallId).HasName("PK__tmp_ms_x__5180CF8A2F4E7649");

            entity.Property(e => e.CallId).HasColumnName("CallID");
            entity.Property(e => e.CategoryId).HasColumnName("CategoryID");
            entity.Property(e => e.Description)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS")
                .HasColumnType("text");
            entity.Property(e => e.FullAddress)
                .HasMaxLength(255)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.Latitude).HasColumnType("decimal(10, 7)");
            entity.Property(e => e.Longitude).HasColumnType("decimal(10, 7)");
            entity.Property(e => e.OpenTime)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.TargeTime)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");

            entity.HasOne(d => d.Category).WithMany(p => p.Calls)
                .HasForeignKey(d => d.CategoryId)
                .HasConstraintName("FK__Calls__CategoryI__33D4B598");

            entity.HasOne(d => d.IdVolunteerNavigation).WithMany(p => p.Calls)
                .HasForeignKey(d => d.IdVolunteer)
                .HasConstraintName("FK__Calls__IdVolunte__34C8D9D1");
        });

        modelBuilder.Entity<Category>(entity =>
        {
            entity.HasKey(e => e.CategoryId).HasName("PK__tmp_ms_x__19093A2B114F793A");

            entity.Property(e => e.CategoryId).HasColumnName("CategoryID");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.VolunteerId).HasName("PK__tmp_ms_x__716F6FCCC48EF310");

            entity.HasIndex(e => e.Idnumber, "UQ__tmp_ms_x__564DB08A03B1A4B7").IsUnique();

            entity.Property(e => e.VolunteerId).HasColumnName("VolunteerID");
            entity.Property(e => e.Address)
                .HasMaxLength(255)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.FullName)
                .HasMaxLength(100)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.Idnumber)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS")
                .HasColumnName("IDNumber");
            entity.Property(e => e.Password)
                .HasMaxLength(255)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.Phone)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
